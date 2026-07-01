using Resume_Studio.AI.Models;

namespace Resume_Studio.AI.Agents
{
    public interface IATSReviewAgent
    {
        Task<AtsReviewResponse> ReviewResumeAsync(string resumeJson);
    }
}
