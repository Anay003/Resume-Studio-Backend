using Resume_Studio.AI.Models;

namespace Resume_Studio.AI.Agents
{
    public interface IJobMatchAgent
    {
        Task<JobMatchResponse> MatchJobAsync(string resumeJson, string jobDescription);
    }
}
