using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Resume_Studio.AI.Models;

namespace Resume_Studio.AI.Clients
{
    public class NvidiaClient : INvidiaClient
    {
        private readonly HttpClient _httpClient;
        private readonly NvidiaOptions _options;
        private readonly ILogger<NvidiaClient> _logger;

        public NvidiaClient(
            HttpClient httpClient, 
            IOptions<NvidiaOptions> options, 
            ILogger<NvidiaClient> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<string> ChatAsync(string systemPrompt, string userContent, double temperature = 0.2, int maxTokens = 4096)
        {
            _logger.LogInformation("NvidiaClient initiating chat completion request.");

            // 1. Get API Key with Environment Variable fallback for security
            var apiKey = !string.IsNullOrWhiteSpace(_options.ApiKey) 
                ? _options.ApiKey 
                : Environment.GetEnvironmentVariable("NVIDIA_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogError("Nvidia API Key is missing. Configure NvidiaAI:ApiKey or set NVIDIA_API_KEY environment variable.");
                throw new InvalidOperationException("Nvidia API Key is not configured.");
            }

            // 2. Prepare HTTP headers
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // 3. Determine endpoint URL
            var baseUrl = _options.BaseUrl.TrimEnd('/');
            var endpointUrl = $"{baseUrl}/chat/completions";

            // 4. Construct payload
            var requestPayload = new ChatRequest
            {
                Model = _options.ChatModel,
                Temperature = temperature,
                MaxTokens = maxTokens,
                Messages = new List<ChatMessage>
                {
                    new ChatMessage { Role = "system", Content = systemPrompt },
                    new ChatMessage { Role = "user", Content = userContent }
                }
            };

            try
            {
                _logger.LogInformation("Sending POST request to {Endpoint} with model {Model}", endpointUrl, _options.ChatModel);
                
                var response = await _httpClient.PostAsJsonAsync(endpointUrl, requestPayload);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorDetails = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Nvidia API request failed. Status Code: {Status}, Details: {Details}", response.StatusCode, errorDetails);
                    throw new HttpRequestException($"Nvidia API request failed with status code {response.StatusCode}. Details: {errorDetails}");
                }

                var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
                var content = result?.Choices?.FirstOrDefault()?.Message?.Content;

                if (string.IsNullOrWhiteSpace(content))
                {
                    _logger.LogWarning("Nvidia API returned an empty completion choice.");
                    return string.Empty;
                }

                _logger.LogInformation("Successfully completed chat generation.");
                return content;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during Nvidia Client ChatAsync execution.");
                throw;
            }
        }
    }
}
