namespace Resume_Studio.DTOs;

public class LearningRoadmapDTO
{
    public string TargetRole { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<RoadmapStepDTO> Steps { get; set; } = new();
}

public class RoadmapStepDTO
{
    public string StepTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Resources { get; set; } = new();
    public string DurationEstimate { get; set; } = string.Empty;
}
