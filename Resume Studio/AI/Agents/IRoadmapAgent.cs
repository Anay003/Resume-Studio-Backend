using Resume_Studio.DTOs;

namespace Resume_Studio.AI.Agents
{
    public interface IRoadmapAgent
    {
        Task<LearningRoadmapDTO> GenerateRoadmapAsync(string resumeJson, string targetRole, string jobDescriptionText);
    }
}
