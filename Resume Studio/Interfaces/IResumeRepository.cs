using Resume_Studio.DTOs;

namespace Resume_Studio.Interfaces;

public interface IResumeRepository
{
    ResumeDataDTO? GetResume();
    void SaveResume(ResumeDataDTO data);
}
