using Resume_Studio.DTOs;

namespace Resume_Studio.Interfaces;

public interface IPdfService
{
    byte[] GenerateResumePdf(ResumeDataDTO data);
    byte[] GenerateRoadmapPdf(LearningRoadmapDTO data);
}
