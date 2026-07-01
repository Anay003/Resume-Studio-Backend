using System.Text.Json;
using Resume_Studio.AI.Clients;
using Resume_Studio.AI.Models;

namespace Resume_Studio.AI.Agents
{
    public class JobMatchAgent : IJobMatchAgent
    {
        private readonly INvidiaClient _nvidiaClient;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<JobMatchAgent> _logger;

        public JobMatchAgent(
            INvidiaClient nvidiaClient, 
            IWebHostEnvironment env, 
            ILogger<JobMatchAgent> logger)
        {
            _nvidiaClient = nvidiaClient;
            _env = env;
            _logger = logger;
        }

        public async Task<JobMatchResponse> MatchJobAsync(string resumeJson, string jobDescription)
        {
            _logger.LogInformation("JobMatchAgent initiating job description match analysis.");

            // 1. Resolve prompt path
            var promptPath = Path.Combine(_env.ContentRootPath, "AI", "Prompts", "JobMatch.txt");
            if (!File.Exists(promptPath))
            {
                _logger.LogError("JobMatch prompt file not found at: {Path}", promptPath);
                throw new FileNotFoundException("Required prompt file 'JobMatch.txt' is missing.", promptPath);
            }

            // 2. Load prompt template
            var template = await File.ReadAllTextAsync(promptPath);

            // 3. Populate template parameters
            var finalPrompt = template
                .Replace("{resumeJson}", resumeJson ?? "{}")
                .Replace("{jobDescription}", jobDescription ?? string.Empty);

            var systemInstruction = "You are a professional recruiting parser. Return ONLY a single, valid JSON block matching the requested schema. Respond with pure JSON content only.";

            // 4. Query client with low temperature (more deterministic match details)
            _logger.LogInformation("Sending Job Match request to Nvidia Client.");
            var rawResult = await _nvidiaClient.ChatAsync(systemInstruction, finalPrompt, temperature: 0.1);

            if (string.IsNullOrWhiteSpace(rawResult))
            {
                _logger.LogWarning("Nvidia Client returned empty response for job match analysis.");
                return new JobMatchResponse { Suggestions = new List<string> { "API returned an empty response. Try again." } };
            }

            // 5. Clean up potential markdown formatting wrappers
            var jsonString = CleanJsonString(rawResult);

            try
            {
                _logger.LogInformation("Attempting to deserialize cleaned LLM JSON Match response.");
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };
                
                var responseDto = JsonSerializer.Deserialize<JobMatchResponse>(jsonString, options);
                
                if (responseDto == null)
                {
                    _logger.LogWarning("Match deserialization returned null.");
                    return new JobMatchResponse { Suggestions = new List<string> { "Failed to structure matching results." } };
                }

                _logger.LogInformation("Successfully matched job description. Score: {Score}", responseDto.MatchScore);
                return responseDto;
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Failed to deserialize JSON response from Nvidia Client. Cleaned string was:\n{CleanedResponse}", jsonString);
                
                return new JobMatchResponse
                {
                    MatchScore = 0,
                    Suggestions = new List<string> { "Failed to analyze layout compatibility. Technical detail: " + jsonEx.Message }
                };
            }
        }

        private string CleanJsonString(string input)
        {
            var cleaned = input.Trim();

            // Strip prefix: ```json or ```
            if (cleaned.StartsWith("```"))
            {
                var firstLineBreak = cleaned.IndexOf('\n');
                if (firstLineBreak != -1)
                {
                    cleaned = cleaned.Substring(firstLineBreak + 1);
                }
                else
                {
                    cleaned = cleaned.Substring(3);
                }
            }

            // Strip suffix: ```
            if (cleaned.EndsWith("```"))
            {
                cleaned = cleaned.Substring(0, cleaned.Length - 3);
            }

            return cleaned.Trim();
        }
    }
}
