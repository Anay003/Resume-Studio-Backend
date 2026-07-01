using System.Text;
using UglyToad.PdfPig;
using Resume_Studio.Interfaces;

namespace Resume_Studio.Services;

public class PdfPigResumeParserService : IResumeParserService
{
    private readonly ILogger<PdfPigResumeParserService> _logger;

    public PdfPigResumeParserService(ILogger<PdfPigResumeParserService> logger)
    {
        _logger = logger;
    }

    public string ExtractTextFromPdf(Stream pdfStream)
    {
        try
        {
            _logger.LogInformation("Starting PDF text extraction using PdfPig.");
            
            // Read bytes from the stream
            using var ms = new MemoryStream();
            pdfStream.CopyTo(ms);
            var bytes = ms.ToArray();
            
            using var document = PdfDocument.Open(bytes);
            var textBuilder = new StringBuilder();
            
            foreach (var page in document.GetPages())
            {
                textBuilder.AppendLine(page.Text);
            }
            
            var extractedText = textBuilder.ToString();
            _logger.LogInformation("Successfully extracted {Length} characters from PDF.", extractedText.Length);
            
            return extractedText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse PDF using PdfPig.");
            throw new InvalidOperationException("Failed to read the PDF file text content.", ex);
        }
    }
}
