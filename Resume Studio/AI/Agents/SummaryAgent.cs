using Resume_Studio.AI.Clients;

namespace Resume_Studio.AI.Agents
{
    public class SummaryAgent : ISummaryAgent
    {
        private readonly INvidiaClient _nvidiaClient;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<SummaryAgent> _logger;

        public SummaryAgent(
            INvidiaClient nvidiaClient, 
            IWebHostEnvironment env, 
            ILogger<SummaryAgent> logger)
        {
            _nvidiaClient = nvidiaClient;
            _env = env;
            _logger = logger;
        }

        public async Task<string> EnhanceSummaryAsync(string currentSummary)
        {
            _logger.LogInformation("SummaryAgent received request to optimize professional summary.");

            // 1. Resolve prompt file path
            var promptPath = Path.Combine(_env.ContentRootPath, "AI", "Prompts", "ImproveSummary.txt");
            if (!File.Exists(promptPath))
            {
                _logger.LogError("ImproveSummary prompt file not found at: {Path}", promptPath);
                throw new FileNotFoundException("Required prompt file 'ImproveSummary.txt' is missing.", promptPath);
            }

            // 2. Load prompt template
            var template = await File.ReadAllTextAsync(promptPath);

            // 3. Populate template parameters
            var finalPrompt = template.Replace("{currentSummary}", currentSummary ?? string.Empty);

            var systemInstruction = "You are an expert resume assistant. Do not include any explanations, Markdown block formatting, or greetings in your output. Return ONLY the improved summary.";

            // 4. Query client
            _logger.LogInformation("Sending populated summary prompt to Nvidia Client.");
            var optimizedResult = await _nvidiaClient.ChatAsync(systemInstruction, finalPrompt, temperature: 0.3);

            // 5. Post-process to remove potential wrapper quotes
            var cleanedResult = optimizedResult.Trim().Trim('"').Trim('\'');
            
            _logger.LogInformation("Successfully optimized and cleaned summary response.");
            return cleanedResult;
        }
    }
}
