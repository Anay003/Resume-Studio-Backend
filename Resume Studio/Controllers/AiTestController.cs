using Microsoft.AspNetCore.Mvc;
using Resume_Studio.AI.Clients;

namespace Resume_Studio.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AiTestController : ControllerBase
    {
        private readonly INvidiaClient _nvidiaClient;
        private readonly ILogger<AiTestController> _logger;

        public AiTestController(INvidiaClient nvidiaClient, ILogger<AiTestController> logger)
        {
            _nvidiaClient = nvidiaClient;
            _logger = logger;
        }

        [HttpPost("test")]
        public async Task<IActionResult> TestConnection([FromBody] string? prompt)
        {
            _logger.LogInformation("Received POST request to test NVIDIA connection.");
            
            var userPrompt = string.IsNullOrWhiteSpace(prompt) ? "Say Hello." : prompt;
            var systemPrompt = "You are a helpful assistant validating API connectivity. Respond briefly.";

            try
            {
                var response = await _nvidiaClient.ChatAsync(systemPrompt, userPrompt);
                
                return Ok(new
                {
                    Status = "Success",
                    PromptSent = userPrompt,
                    ResponseReceived = response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to connect to NVIDIA API during test endpoint call.");
                return StatusCode(500, new
                {
                    Status = "Failure",
                    Message = ex.Message,
                    Details = ex.InnerException?.Message
                });
            }
        }
    }
}
