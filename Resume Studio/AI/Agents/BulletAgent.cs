using Resume_Studio.AI.Clients;

namespace Resume_Studio.AI.Agents
{
    public class BulletAgent : IBulletAgent
    {
        private readonly INvidiaClient _nvidiaClient;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<BulletAgent> _logger;

        public BulletAgent(
            INvidiaClient nvidiaClient, 
            IWebHostEnvironment env, 
            ILogger<BulletAgent> logger)
        {
            _nvidiaClient = nvidiaClient;
            _env = env;
            _logger = logger;
        }

        public async Task<string> ImproveBulletAsync(string currentBullet)
        {
            _logger.LogInformation("BulletAgent received request to optimize experience bullet point.");

            // 1. Resolve prompt file path
            var promptPath = Path.Combine(_env.ContentRootPath, "AI", "Prompts", "ImproveBullet.txt");
            if (!File.Exists(promptPath))
            {
                _logger.LogError("ImproveBullet prompt file not found at: {Path}", promptPath);
                throw new FileNotFoundException("Required prompt file 'ImproveBullet.txt' is missing.", promptPath);
            }

            // 2. Load prompt template
            var template = await File.ReadAllTextAsync(promptPath);

            // 3. Populate template parameters
            var finalPrompt = template.Replace("{currentBullet}", currentBullet ?? string.Empty);

            var systemInstruction = "You are a professional resume optimizer. Do not include any headers, descriptions, lists, or formatting. Return ONLY the single optimized achievement bullet point text.";

            // 4. Query client
            _logger.LogInformation("Sending populated bullet prompt to Nvidia Client.");
            var optimizedResult = await _nvidiaClient.ChatAsync(systemInstruction, finalPrompt, temperature: 0.3);

            // 5. Post-process to strip leading bullet characters, quotes, or whitespace
            var cleanedResult = optimizedResult.Trim()
                .TrimStart('-', '*', '•', ' ')
                .Trim()
                .Trim('"')
                .Trim('\'');

            _logger.LogInformation("Successfully optimized and cleaned bullet point response.");
            return cleanedResult;
        }
    }
}
