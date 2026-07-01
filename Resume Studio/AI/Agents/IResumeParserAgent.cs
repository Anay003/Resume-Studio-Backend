using Resume_Studio.DTOs;

namespace Resume_Studio.AI.Agents
{
    public interface IResumeParserAgent
    {
        Task<ResumeDataDTO> ParseResumeAsync(string resumeText);
    }
}
