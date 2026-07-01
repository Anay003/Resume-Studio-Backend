using Resume_Studio.DTOs;

namespace Resume_Studio.AI.Models
{
    public class JobMatchRequest
    {
        public ResumeDataDTO ResumeData { get; set; } = new();
        public string JobDescriptionText { get; set; } = string.Empty;
    }
}
