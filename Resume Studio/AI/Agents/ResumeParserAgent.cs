using System.Text.Json;
using Resume_Studio.AI.Clients;
using Resume_Studio.DTOs;

namespace Resume_Studio.AI.Agents
{
    public class ResumeParserAgent : IResumeParserAgent
    {
        private readonly INvidiaClient _nvidiaClient;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ResumeParserAgent> _logger;

        public ResumeParserAgent(
            INvidiaClient nvidiaClient, 
            IWebHostEnvironment env, 
            ILogger<ResumeParserAgent> logger)
        {
            _nvidiaClient = nvidiaClient;
            _env = env;
            _logger = logger;
        }

        public async Task<ResumeDataDTO> ParseResumeAsync(string resumeText)
        {
            _logger.LogInformation("ResumeParserAgent initiating unstructured resume text parsing.");

            if (string.IsNullOrWhiteSpace(resumeText))
            {
                _logger.LogWarning("Empty resume text passed to parser agent. Returning empty ResumeDataDTO.");
                return new ResumeDataDTO();
            }

            // 1. Resolve prompt file path
            var promptPath = Path.Combine(_env.ContentRootPath, "AI", "Prompts", "ResumeParser.txt");
            if (!File.Exists(promptPath))
            {
                _logger.LogError("ResumeParser prompt file not found at: {Path}", promptPath);
                throw new FileNotFoundException("Required prompt file 'ResumeParser.txt' is missing.", promptPath);
            }

            // 2. Load prompt template
            var template = await File.ReadAllTextAsync(promptPath);

            // 3. Populate template parameters
            var finalPrompt = template.Replace("{resumeText}", resumeText);

            var systemInstruction = "You are a professional JSON parser. You receive unstructured resume text and output ONLY a single, valid JSON block matching the requested schema. Do not include markdown code block wrappers (like ```json). Respond with pure JSON content only.";

            // 4. Query client (use low temperature for factual data schema extraction)
            _logger.LogInformation("Sending parsing request to Nvidia Client.");
            var rawResult = await _nvidiaClient.ChatAsync(systemInstruction, finalPrompt, temperature: 0.1);

            if (string.IsNullOrWhiteSpace(rawResult))
            {
                _logger.LogWarning("Nvidia Client returned empty response for resume parsing.");
                return new ResumeDataDTO();
            }

            // 5. Clean up potential markdown code block formatting wrappers
            var jsonString = CleanJsonString(rawResult);

            try
            {
                _logger.LogInformation("Attempting to deserialize cleaned LLM JSON response.");
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true,
                    ReadCommentHandling = JsonCommentHandling.Skip
                };
                
                var parsedDto = JsonSerializer.Deserialize<ResumeDataDTO>(jsonString, options);
                
                if (parsedDto == null)
                {
                    _logger.LogWarning("Deserialization returned null. Fallback to empty ResumeDataDTO.");
                    return new ResumeDataDTO();
                }

                _logger.LogInformation("Successfully parsed resume text into ResumeDataDTO.");
                return parsedDto;
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Failed to deserialize JSON response from Nvidia Client. Raw Response was:\n{RawResponse}\nCleaned string was:\n{CleanedResponse}", rawResult, jsonString);
                
                // Return a DTO prefilled with the raw text in the professional summary as a fallback
                return new ResumeDataDTO
                {
                    ProfessionalSummary = "Failed to parse structured details automatically. Raw Text Extracted:\n\n" + resumeText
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
