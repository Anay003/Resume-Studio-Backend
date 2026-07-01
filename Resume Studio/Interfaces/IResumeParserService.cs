namespace Resume_Studio.Interfaces;

public interface IResumeParserService
{
    string ExtractTextFromPdf(Stream pdfStream);
}
