using Resume_Studio.DTOs;

namespace Resume_Studio.AI.Models
{
    public class RoadmapRequest
    {
        public ResumeDataDTO ResumeData { get; set; } = new();
        public string TargetRole { get; set; } = string.Empty;
        public string JobDescriptionText { get; set; } = string.Empty;
    }
}
