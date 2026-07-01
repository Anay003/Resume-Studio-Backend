namespace Resume_Studio.DTOs;

public class ResumeDataDTO
{
    public PersonalInfoDTO PersonalInfo { get; set; } = new();
    public string ProfessionalSummary { get; set; } = string.Empty;
    public SkillsDTO Skills { get; set; } = new();
    public List<ExperienceDTO> Experience { get; set; } = new();
    public List<ProjectDTO> Projects { get; set; } = new();
    public List<EducationDTO> Education { get; set; } = new();
    public List<CertificationDTO> Certifications { get; set; } = new();
    public List<string> Achievements { get; set; } = new();
    public List<string> Languages { get; set; } = new();
}
