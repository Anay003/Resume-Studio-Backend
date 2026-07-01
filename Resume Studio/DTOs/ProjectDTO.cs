namespace Resume_Studio.DTOs;

public class ProjectDTO
{
    public string Title { get; set; } = string.Empty;
    public string TechnologyStack { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string GitHubUrl { get; set; } = string.Empty;
    public string LiveUrl { get; set; } = string.Empty;
    public List<string> Highlights { get; set; } = new();
}
