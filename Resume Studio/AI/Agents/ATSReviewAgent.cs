using System.Text.Json;
using Resume_Studio.AI.Clients;
using Resume_Studio.AI.Models;

namespace Resume_Studio.AI.Agents
{
    public class ATSReviewAgent : IATSReviewAgent
    {
        private readonly INvidiaClient _nvidiaClient;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ATSReviewAgent> _logger;

        public ATSReviewAgent(
            INvidiaClient nvidiaClient, 
            IWebHostEnvironment env, 
            ILogger<ATSReviewAgent> logger)
        {
            _nvidiaClient = nvidiaClient;
            _env = env;
            _logger = logger;
        }

        public async Task<AtsReviewResponse> ReviewResumeAsync(string resumeJson)
        {
            _logger.LogInformation("ATSReviewAgent initiating ATS resume audit.");

            // 1. Resolve prompt path
            var promptPath = Path.Combine(_env.ContentRootPath, "AI", "Prompts", "ATSReview.txt");
            if (!File.Exists(promptPath))
            {
                _logger.LogError("ATSReview prompt file not found at: {Path}", promptPath);
                throw new FileNotFoundException("Required prompt file 'ATSReview.txt' is missing.", promptPath);
            }

            // 2. Load prompt template
            var template = await File.ReadAllTextAsync(promptPath);

            // 3. Populate template parameters
            var finalPrompt = template.Replace("{resumeJson}", resumeJson ?? "{}");

            var systemInstruction = "You are a professional ATS auditing parser. Return ONLY a single, valid JSON block matching the requested schema. Respond with pure JSON content only.";

            // 4. Query client
            _logger.LogInformation("Sending ATS Review request to Nvidia Client.");
            var rawResult = await _nvidiaClient.ChatAsync(systemInstruction, finalPrompt, temperature: 0.2);

            if (string.IsNullOrWhiteSpace(rawResult))
            {
                _logger.LogWarning("Nvidia Client returned empty response for ATS review.");
                return new AtsReviewResponse { ImprovementSuggestions = new List<string> { "API returned empty response. Try again." } };
            }

            // 5. Clean up potential markdown formatting wrappers
            var jsonString = CleanJsonString(rawResult);

            try
            {
                _logger.LogInformation("Attempting to deserialize cleaned LLM JSON ATS Review response.");
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };
                
                var responseDto = JsonSerializer.Deserialize<AtsReviewResponse>(jsonString, options);
                
                if (responseDto == null)
                {
                    _logger.LogWarning("ATS Review deserialization returned null.");
                    return new AtsReviewResponse { ImprovementSuggestions = new List<string> { "Failed to structure ATS review results." } };
                }

                _logger.LogInformation("Successfully completed ATS audit. Score: {Score}", responseDto.AtsScore);
                return responseDto;
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Failed to deserialize JSON response from Nvidia Client. Cleaned string was:\n{CleanedResponse}", jsonString);
                
                return new AtsReviewResponse
                {
                    AtsScore = 0,
                    ImprovementSuggestions = new List<string> { "Failed to complete ATS audit parsing. Technical detail: " + jsonEx.Message }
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
