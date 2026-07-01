using System.Text.Json;
using Resume_Studio.AI.Clients;
using Resume_Studio.DTOs;

namespace Resume_Studio.AI.Agents
{
    public class RoadmapAgent : IRoadmapAgent
    {
        private readonly INvidiaClient _nvidiaClient;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<RoadmapAgent> _logger;

        public RoadmapAgent(
            INvidiaClient nvidiaClient,
            IWebHostEnvironment env,
            ILogger<RoadmapAgent> logger)
        {
            _nvidiaClient = nvidiaClient;
            _env = env;
            _logger = logger;
        }

        public async Task<LearningRoadmapDTO> GenerateRoadmapAsync(string resumeJson, string targetRole, string jobDescriptionText)
        {
            _logger.LogInformation("RoadmapAgent initiating AI-powered roadmap generation for role: {Role}", targetRole);

            // 1. Resolve prompt path
            var promptPath = Path.Combine(_env.ContentRootPath, "AI", "Prompts", "LearningRoadmap.txt");
            if (!File.Exists(promptPath))
            {
                _logger.LogError("LearningRoadmap prompt file not found at: {Path}", promptPath);
                throw new FileNotFoundException("Required prompt file 'LearningRoadmap.txt' is missing.", promptPath);
            }

            // 2. Load and populate prompt template
            var template = await File.ReadAllTextAsync(promptPath);
            var finalPrompt = template
                .Replace("{resumeJson}", resumeJson ?? "{}")
                .Replace("{targetRole}", targetRole ?? string.Empty)
                .Replace("{jobDescription}", string.IsNullOrWhiteSpace(jobDescriptionText)
                    ? "(No job description provided — generate based on industry standards for this role.)"
                    : jobDescriptionText);

            var systemInstruction = "You are a career development expert. Return ONLY a single, valid JSON block matching the requested schema. Respond with pure JSON content only. No markdown, no explanations.";

            // 3. Query Nvidia client (slightly higher temperature for creative roadmap generation)
            _logger.LogInformation("Sending Learning Roadmap request to Nvidia Client.");
            var rawResult = await _nvidiaClient.ChatAsync(systemInstruction, finalPrompt, temperature: 0.3);

            if (string.IsNullOrWhiteSpace(rawResult))
            {
                _logger.LogWarning("Nvidia Client returned empty response for roadmap generation.");
                return BuildFallbackRoadmap(targetRole ?? string.Empty);
            }

            // 4. Clean up potential markdown wrappers
            var jsonString = CleanJsonString(rawResult);

            try
            {
                _logger.LogInformation("Attempting to deserialize cleaned LLM JSON Roadmap response.");
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };

                var responseDto = JsonSerializer.Deserialize<LearningRoadmapDTO>(jsonString, options);

                if (responseDto == null || string.IsNullOrWhiteSpace(responseDto.TargetRole))
                {
                    _logger.LogWarning("Roadmap deserialization returned null or empty result.");
                    return BuildFallbackRoadmap(targetRole ?? string.Empty);
                }

                _logger.LogInformation("Successfully generated AI roadmap with {StepCount} steps for role: {Role}",
                    responseDto.Steps.Count, responseDto.TargetRole);
                return responseDto;
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Failed to deserialize roadmap JSON from Nvidia Client. Cleaned string was:\n{CleanedResponse}", jsonString);
                return BuildFallbackRoadmap(targetRole ?? string.Empty);
            }
        }

        private static LearningRoadmapDTO BuildFallbackRoadmap(string targetRole) => new()
        {
            TargetRole = targetRole,
            Description = "A general learning pathway toward your target role. Retry for an AI-personalized version.",
            Steps = new List<RoadmapStepDTO>
            {
                new()
                {
                    StepTitle = "Assess Your Current Skill Gaps",
                    Description = "Review the job requirements for your target role and identify skills you currently lack.",
                    DurationEstimate = "1 week",
                    Resources = new List<string>
                    {
                        "Research top job listings for your target role on LinkedIn",
                        "Compare required skills against your current resume",
                        "Create a prioritized list of skills to develop"
                    }
                },
                new()
                {
                    StepTitle = "Build Core Technical Competencies",
                    Description = "Focus on the most critical technical skills required for the target role through structured learning.",
                    DurationEstimate = "2-3 months",
                    Resources = new List<string>
                    {
                        "Enroll in a relevant Udemy or Coursera course for your target domain",
                        "Complete hands-on projects to demonstrate the skills learned",
                        "Contribute to open-source projects in your target technology stack"
                    }
                },
                new()
                {
                    StepTitle = "Update Your Portfolio & Resume",
                    Description = "Document and showcase your newly acquired skills with tangible project evidence.",
                    DurationEstimate = "2 weeks",
                    Resources = new List<string>
                    {
                        "Add new projects to your GitHub portfolio",
                        "Rewrite your resume to highlight new skills and projects",
                        "Update your LinkedIn profile with new certifications"
                    }
                }
            }
        };

        private string CleanJsonString(string input)
        {
            var cleaned = input.Trim();

            // Strip prefix: ```json or ```
            if (cleaned.StartsWith("```"))
            {
                var firstLineBreak = cleaned.IndexOf('\n');
                if (firstLineBreak != -1)
                    cleaned = cleaned.Substring(firstLineBreak + 1);
                else
                    cleaned = cleaned.Substring(3);
            }

            // Strip suffix: ```
            if (cleaned.EndsWith("```"))
                cleaned = cleaned.Substring(0, cleaned.Length - 3);

            return cleaned.Trim();
        }
    }
}
