namespace Resume_Studio.AI.Clients
{
    public interface INvidiaClient
    {
        Task<string> ChatAsync(string systemPrompt, string userContent, double temperature = 0.2, int maxTokens = 4096);
    }
}
