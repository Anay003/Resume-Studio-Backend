namespace Resume_Studio.AI.Models
{
    public class JobMatchResponse
    {
        public int MatchScore { get; set; }
        public List<string> MissingSkills { get; set; } = new();
        public List<string> Suggestions { get; set; } = new();
    }

    public class AtsReviewResponse
    {
        public int AtsScore { get; set; }
        public List<string> FormattingIssues { get; set; } = new();
        public List<string> KeywordMatches { get; set; } = new();
        public List<string> MissingKeywords { get; set; } = new();
        public List<string> ImprovementSuggestions { get; set; } = new();
    }
}
