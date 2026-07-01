using FluentValidation;
using Resume_Studio.DTOs;

namespace Resume_Studio.Validators;

public class ResumeDataValidator : AbstractValidator<ResumeDataDTO>
{
    public ResumeDataValidator()
    {
        RuleFor(x => x.PersonalInfo)
            .NotNull().WithMessage("Personal Information is required.");

        RuleFor(x => x.PersonalInfo.FullName)
            .NotEmpty().WithMessage("Full Name is required.");

        RuleFor(x => x.PersonalInfo.Email)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleForEach(x => x.Experience).ChildRules(exp =>
        {
            exp.RuleFor(e => e.Company)
                .NotEmpty().WithMessage("Company name is required.");
            exp.RuleFor(e => e.Role)
                .NotEmpty().WithMessage("Role/Job Title is required.");
        });

        RuleForEach(x => x.Projects).ChildRules(proj =>
        {
            proj.RuleFor(p => p.Title)
                .NotEmpty().WithMessage("Project Title is required.");
        });

        RuleForEach(x => x.Education).ChildRules(edu =>
        {
            edu.RuleFor(e => e.Degree)
                .NotEmpty().WithMessage("Degree/Certificate name is required.");
            edu.RuleFor(e => e.Institution)
                .NotEmpty().WithMessage("Institution name is required.");
        });

        RuleForEach(x => x.Certifications).ChildRules(cert =>
        {
            cert.RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Certification Name is required.");
            cert.RuleFor(c => c.Issuer)
                .NotEmpty().WithMessage("Issuer is required.");
        });
    }
}
