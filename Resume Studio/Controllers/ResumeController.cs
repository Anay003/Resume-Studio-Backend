using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Resume_Studio.DTOs;
using Resume_Studio.Interfaces;
using Resume_Studio.AI.Agents;
using Resume_Studio.AI.Models;
using System.Text.Json;

namespace Resume_Studio.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResumeController : ControllerBase
{
    private readonly IResumeRepository _repository;
    private readonly IResumeParserService _parserService;
    private readonly IValidator<ResumeDataDTO> _validator;
    private readonly ISummaryAgent _summaryAgent;
    private readonly IResumeParserAgent _parserAgent;
    private readonly IBulletAgent _bulletAgent;
    private readonly IJobMatchAgent _jobMatchAgent;
    private readonly IATSReviewAgent _atsReviewAgent;
    private readonly IRoadmapAgent _roadmapAgent;
    private readonly ILogger<ResumeController> _logger;

    public ResumeController(
        IResumeRepository repository,
        IResumeParserService parserService,
        IValidator<ResumeDataDTO> validator,
        ISummaryAgent summaryAgent,
        IResumeParserAgent parserAgent,
        IBulletAgent bulletAgent,
        IJobMatchAgent jobMatchAgent,
        IATSReviewAgent atsReviewAgent,
        IRoadmapAgent roadmapAgent,
        ILogger<ResumeController> logger)
    {
        _repository = repository;
        _parserService = parserService;
        _validator = validator;
        _summaryAgent = summaryAgent;
        _parserAgent = parserAgent;
        _bulletAgent = bulletAgent;
        _jobMatchAgent = jobMatchAgent;
        _atsReviewAgent = atsReviewAgent;
        _roadmapAgent = roadmapAgent;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetResume()
    {
        _logger.LogInformation("Retrieving cached resume data.");
        var resume = _repository.GetResume();
        if (resume == null)
        {
            _logger.LogInformation("No cached resume data found.");
            return NoContent();
        }
        return Ok(resume);
    }

    [HttpPost]
    public IActionResult SaveResume([FromBody] ResumeDataDTO data)
    {
        _logger.LogInformation("Attempting to save resume data.");
        
        var validationResult = _validator.Validate(data);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Resume validation failed with {Count} errors.", validationResult.Errors.Count);
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _repository.SaveResume(data);
        _logger.LogInformation("Successfully saved resume data to cache.");
        return Ok(new { Message = "Resume data cached successfully." });
    }

    [HttpPost("parse")]
    public async Task<IActionResult> ParseResume(IFormFile file)
    {
        _logger.LogInformation("Received file for parsing.");
        if (file == null || file.Length == 0)
        {
            _logger.LogWarning("No file uploaded or file is empty.");
            return BadRequest("Please upload a valid PDF file.");
        }

        if (!file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) && 
            !Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Uploaded file is not a PDF: {Name}", file.FileName);
            return BadRequest("Only PDF documents are supported.");
        }

        using var stream = file.OpenReadStream();
        var extractedText = _parserService.ExtractTextFromPdf(stream);

        _logger.LogInformation("Extracted {CharCount} characters from PDF. Dispatching to ResumeParserAgent.", extractedText?.Length ?? 0);
        var parsedData = await _parserAgent.ParseResumeAsync(extractedText ?? string.Empty);

        return Ok(new { 
            FileName = file.FileName,
            ExtractedText = extractedText,
            ParsedData = parsedData,
            Message = "PDF parsed successfully via AI."
        });
    }

    [HttpPost("enhance")]
    public async Task<IActionResult> EnhanceSummary([FromBody] string currentSummary)
    {
        _logger.LogInformation("Enhancing summary via SummaryAgent.");
        var enhanced = await _summaryAgent.EnhanceSummaryAsync(currentSummary);
        return Ok(new { EnhancedSummary = enhanced });
    }

    [HttpPost("improve-bullet")]
    public async Task<IActionResult> ImproveBullet([FromBody] string currentBullet)
    {
        _logger.LogInformation("Improving bullet point via BulletAgent.");
        var enhanced = await _bulletAgent.ImproveBulletAsync(currentBullet);
        return Ok(new { EnhancedBullet = enhanced });
    }

    [HttpPost("match")]
    public async Task<IActionResult> MatchJob([FromBody] JobMatchRequest request)
    {
        _logger.LogInformation("Received request for Job Match analysis.");
        if (request == null || string.IsNullOrWhiteSpace(request.JobDescriptionText))
        {
            return BadRequest("Job description details cannot be empty.");
        }

        var resumeJson = JsonSerializer.Serialize(request.ResumeData);
        var matchResult = await _jobMatchAgent.MatchJobAsync(resumeJson, request.JobDescriptionText);
        return Ok(matchResult);
    }

    [HttpPost("ats-review")]
    public async Task<IActionResult> AtsReview([FromBody] ResumeDataDTO resumeData)
    {
        _logger.LogInformation("Received request for ATS compatibility audit.");
        if (resumeData == null)
        {
            return BadRequest("Resume data cannot be empty.");
        }

        var resumeJson = JsonSerializer.Serialize(resumeData);
        var reviewResult = await _atsReviewAgent.ReviewResumeAsync(resumeJson);
        return Ok(reviewResult);
    }

    [HttpPost("roadmap")]
    public async Task<IActionResult> GenerateRoadmap([FromBody] RoadmapRequest request)
    {
        _logger.LogInformation("Received request for AI Learning Roadmap generation. Role: {Role}", request?.TargetRole);
        if (request == null || string.IsNullOrWhiteSpace(request.TargetRole))
        {
            return BadRequest("Target career role is required to generate a roadmap.");
        }

        var resumeJson = JsonSerializer.Serialize(request.ResumeData);
        var roadmap = await _roadmapAgent.GenerateRoadmapAsync(
            resumeJson,
            request.TargetRole,
            request.JobDescriptionText ?? string.Empty);

        return Ok(roadmap);
    }
}
