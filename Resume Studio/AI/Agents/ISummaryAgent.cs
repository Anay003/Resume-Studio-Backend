namespace Resume_Studio.AI.Agents
{
    public interface ISummaryAgent
    {
        Task<string> EnhanceSummaryAsync(string currentSummary);
    }
}
