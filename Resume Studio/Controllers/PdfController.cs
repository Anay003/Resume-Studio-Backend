using Microsoft.AspNetCore.Mvc;
using Resume_Studio.DTOs;
using Resume_Studio.Interfaces;

namespace Resume_Studio.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PdfController : ControllerBase
{
    private readonly IPdfService _pdfService;
    private readonly ILogger<PdfController> _logger;

    public PdfController(IPdfService pdfService, ILogger<PdfController> logger)
    {
        _pdfService = pdfService;
        _logger = logger;
    }

    [HttpPost("resume")]
    public IActionResult GenerateResumePdf([FromBody] ResumeDataDTO data)
    {
        _logger.LogInformation("Request received for PDF resume generation.");
        if (data == null)
        {
            _logger.LogWarning("Resume generation request body is null.");
            return BadRequest("Resume data is required.");
        }

        var pdfBytes = _pdfService.GenerateResumePdf(data);
        var fileName = !string.IsNullOrWhiteSpace(data.PersonalInfo.FullName) 
            ? $"{data.PersonalInfo.FullName.Replace(" ", "_")}_Resume.pdf" 
            : "Resume.pdf";

        _logger.LogInformation("Successfully generated PDF file ({Length} bytes) for {Name}", pdfBytes.Length, data.PersonalInfo.FullName);
        return File(pdfBytes, "application/pdf", fileName);
    }

    [HttpPost("roadmap")]
    public IActionResult GenerateRoadmapPdf([FromBody] LearningRoadmapDTO data)
    {
        _logger.LogInformation("Request received for PDF roadmap generation.");
        if (data == null)
        {
            _logger.LogWarning("Roadmap generation request body is null.");
            return BadRequest("Roadmap data is required.");
        }

        var pdfBytes = _pdfService.GenerateRoadmapPdf(data);
        var fileName = !string.IsNullOrWhiteSpace(data.TargetRole) 
            ? $"{data.TargetRole.Replace(" ", "_")}_Roadmap.pdf" 
            : "Roadmap.pdf";

        _logger.LogInformation("Successfully generated PDF file ({Length} bytes) for roadmap: {Role}", pdfBytes.Length, data.TargetRole);
        return File(pdfBytes, "application/pdf", fileName);
    }
}
