using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Resume_Studio.DTOs;
using Resume_Studio.Interfaces;

namespace Resume_Studio.Services;

public class QuestPdfService : IPdfService
{
    public byte[] GenerateResumePdf(ResumeDataDTO data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.PageColor(Colors.White);
                
                // Base default text style resembling professional standard
                page.DefaultTextStyle(x => x
                    .FontFamily("Times New Roman")
                    .FontSize(10.5f)
                    .LineHeight(1.3f)
                    .FontColor(Colors.Grey.Darken4));

                page.Content().Column(col =>
                {
                    // 1. Header Section
                    col.Item().Element(c => ComposeHeader(c, data));
                    col.Item().PaddingBottom(12);

                    // 2. Professional Summary Section
                    if (!string.IsNullOrWhiteSpace(data.ProfessionalSummary))
                    {
                        col.Item().Element(c => ComposeSectionTitle(c, "Professional Summary"));
                        col.Item().Text(data.ProfessionalSummary).Justify();
                        col.Item().PaddingBottom(12);
                    }

                    // 3. Technical Skills Section
                    if (HasSkills(data.Skills))
                    {
                        col.Item().Element(c => ComposeSectionTitle(c, "Technical Skills"));
                        col.Item().Element(c => ComposeSkills(c, data.Skills));
                        col.Item().PaddingBottom(12);
                    }

                    // 4. Work Experience Section
                    if (data.Experience != null && data.Experience.Any())
                    {
                        col.Item().Element(c => ComposeSectionTitle(c, "Work Experience"));
                        foreach (var exp in data.Experience)
                        {
                            col.Item().Element(c => ComposeExperienceItem(c, exp));
                        }
                    }

                    // 5. Personal Projects Section
                    if (data.Projects != null && data.Projects.Any())
                    {
                        col.Item().Element(c => ComposeSectionTitle(c, "Personal Projects"));
                        foreach (var proj in data.Projects)
                        {
                            col.Item().Element(c => ComposeProjectItem(c, proj));
                        }
                    }

                    // 6. Education Section
                    if (data.Education != null && data.Education.Any())
                    {
                        col.Item().Element(c => ComposeSectionTitle(c, "Education"));
                        foreach (var edu in data.Education)
                        {
                            col.Item().Element(c => ComposeEducationItem(c, edu));
                        }
                    }

                    // 7. Certifications Section
                    if (data.Certifications != null && data.Certifications.Any())
                    {
                        col.Item().Element(c => ComposeSectionTitle(c, "Certifications"));
                        col.Item().Element(c => ComposeCertifications(c, data.Certifications));
                        col.Item().PaddingBottom(12);
                    }

                    // 8. Achievements & Languages Section
                    if ((data.Achievements != null && data.Achievements.Any()) || (data.Languages != null && data.Languages.Any()))
                    {
                        col.Item().Row(row =>
                        {
                            row.Spacing(20);

                            if (data.Achievements != null && data.Achievements.Any())
                            {
                                row.RelativeItem().Column(achCol =>
                                {
                                    ComposeSectionTitle(achCol.Item(), "Achievements");
                                    foreach (var ach in data.Achievements)
                                    {
                                        achCol.Item().Element(c => ComposeBullet(c, ach));
                                    }
                                });
                            }

                            if (data.Languages != null && data.Languages.Any())
                            {
                                row.RelativeItem().Column(langCol =>
                                {
                                    ComposeSectionTitle(langCol.Item(), "Languages");
                                    foreach (var lang in data.Languages)
                                    {
                                        langCol.Item().Element(c => ComposeBullet(c, lang));
                                    }
                                });
                            }
                        });
                    }
                });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateRoadmapPdf(LearningRoadmapDTO data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10.5f).LineHeight(1.4f));

                page.Header().Column(col =>
                {
                    col.Item().Text($"Learning Roadmap: {data.TargetRole}").FontSize(20).Bold().FontColor(Colors.Blue.Darken3);
                    col.Item().Text(data.Description).FontSize(11).Italic().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });

                page.Content().Column(col =>
                {
                    col.Spacing(15);
                    
                    int stepNum = 1;
                    foreach (var step in data.Steps)
                    {
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Background(Colors.Grey.Lighten5).Padding(12).Column(stepCol =>
                        {
                            stepCol.Item().Text($"Step {stepNum++}: {step.StepTitle}").FontSize(12).Bold().FontColor(Colors.Blue.Darken2);
                            if (!string.IsNullOrWhiteSpace(step.DurationEstimate))
                            {
                                stepCol.Item().Text($"Estimated Duration: {step.DurationEstimate}").FontSize(9.5f).Italic().FontColor(Colors.Grey.Darken2);
                            }
                            stepCol.Item().PaddingTop(4).Text(step.Description).FontSize(10);
                            
                            if (step.Resources != null && step.Resources.Any())
                            {
                                stepCol.Item().PaddingTop(6).Text("Recommended Resources:").FontSize(9.5f).Bold();
                                foreach (var res in step.Resources)
                                {
                                    stepCol.Item().PaddingLeft(10).Text($"• {res}").FontSize(9);
                                }
                            }
                        });
                    }
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void ComposeHeader(IContainer container, ResumeDataDTO data)
    {
        container.Column(col =>
        {
            col.Item().AlignCenter().Text(data.PersonalInfo.FullName).FontFamily("Arial").FontSize(22).Bold().FontColor(Colors.Black);
            
            if (!string.IsNullOrWhiteSpace(data.PersonalInfo.CurrentRole))
            {
                col.Item().AlignCenter().Text(data.PersonalInfo.CurrentRole).FontFamily("Arial").FontSize(11).SemiBold().FontColor(Colors.Grey.Darken2);
            }

            col.Item().PaddingTop(4).AlignCenter().Row(row =>
            {
                var links = new List<string>();
                if (!string.IsNullOrWhiteSpace(data.PersonalInfo.Email)) links.Add(data.PersonalInfo.Email);
                if (!string.IsNullOrWhiteSpace(data.PersonalInfo.Phone)) links.Add(data.PersonalInfo.Phone);
                if (!string.IsNullOrWhiteSpace(data.PersonalInfo.Location)) links.Add(data.PersonalInfo.Location);
                if (!string.IsNullOrWhiteSpace(data.PersonalInfo.LinkedIn)) links.Add(data.PersonalInfo.LinkedIn);
                if (!string.IsNullOrWhiteSpace(data.PersonalInfo.GitHub)) links.Add(data.PersonalInfo.GitHub);
                if (!string.IsNullOrWhiteSpace(data.PersonalInfo.Portfolio)) links.Add(data.PersonalInfo.Portfolio);

                row.RelativeItem().AlignCenter().Text(string.Join("  |  ", links)).FontSize(9).FontColor(Colors.Grey.Darken2);
            });
        });
    }

    private static void ComposeSectionTitle(IContainer container, string title)
    {
        container.Column(col =>
        {
            col.Item().Text(title.ToUpper()).FontFamily("Arial").FontSize(11).Bold().FontColor(Colors.Black);
            col.Item().PaddingTop(2).LineHorizontal(1).LineColor(Colors.Black);
            col.Item().PaddingBottom(6);
        });
    }

    private static bool HasSkills(SkillsDTO skills)
    {
        return skills.ProgrammingLanguages.Any() ||
               skills.Frameworks.Any() ||
               skills.Databases.Any() ||
               skills.Cloud.Any() ||
               skills.DevOps.Any() ||
               skills.Tools.Any() ||
               skills.SoftSkills.Any();
    }

    private static void ComposeSkills(IContainer container, SkillsDTO skills)
    {
        container.Column(col =>
        {
            col.Spacing(2);
            ComposeSkillRow(col, "Languages:", skills.ProgrammingLanguages);
            ComposeSkillRow(col, "Frameworks:", skills.Frameworks);
            ComposeSkillRow(col, "Databases:", skills.Databases);
            ComposeSkillRow(col, "Cloud Services:", skills.Cloud);
            ComposeSkillRow(col, "DevOps:", skills.DevOps);
            ComposeSkillRow(col, "Tools & Platforms:", skills.Tools);
            ComposeSkillRow(col, "Soft Skills:", skills.SoftSkills);
        });
    }

    private static void ComposeSkillRow(ColumnDescriptor col, string label, List<string> vals)
    {
        if (vals == null || !vals.Any()) return;
        col.Item().Row(row =>
        {
            row.ConstantItem(120).Text(label).FontFamily("Arial").FontSize(9.5f).Bold();
            row.RelativeItem().Text(string.Join(", ", vals)).FontSize(9.5f);
        });
    }

    private static void ComposeExperienceItem(IContainer container, ExperienceDTO exp)
    {
        container.PaddingBottom(8).Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Text(t =>
                {
                    t.Span(exp.Role).FontFamily("Arial").FontSize(10).Bold();
                    t.Span(" at ").FontSize(10);
                    t.Span(exp.Company).FontFamily("Arial").FontSize(10).SemiBold();
                });
                
                var dates = $"{exp.StartDate} - {(exp.CurrentlyWorking ? "Present" : exp.EndDate)}";
                if (!string.IsNullOrWhiteSpace(exp.Location))
                {
                    dates += $" | {exp.Location}";
                }
                row.AutoItem().Text(dates).FontSize(9).Italic().FontColor(Colors.Grey.Darken2);
            });

            if (exp.Responsibilities != null && exp.Responsibilities.Any())
            {
                foreach (var resp in exp.Responsibilities)
                {
                    col.Item().Element(c => ComposeBullet(c, resp));
                }
            }

            if (exp.Achievements != null && exp.Achievements.Any())
            {
                col.Item().PaddingTop(3).Text("Key Achievements:").FontFamily("Arial").FontSize(9).Bold().FontColor(Colors.Grey.Darken3);
                foreach (var ach in exp.Achievements)
                {
                    col.Item().Element(c => ComposeBullet(c, ach));
                }
            }
        });
    }

    private static void ComposeProjectItem(IContainer container, ProjectDTO proj)
    {
        container.PaddingBottom(8).Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Text(t =>
                {
                    t.Span(proj.Title).FontFamily("Arial").FontSize(10).Bold();
                    if (!string.IsNullOrWhiteSpace(proj.TechnologyStack))
                    {
                        t.Span($" ({proj.TechnologyStack})").FontSize(9).FontColor(Colors.Grey.Darken2);
                    }
                });

                var urls = new List<string>();
                if (!string.IsNullOrWhiteSpace(proj.LiveUrl)) urls.Add(proj.LiveUrl);
                if (!string.IsNullOrWhiteSpace(proj.GitHubUrl)) urls.Add(proj.GitHubUrl);

                if (urls.Any())
                {
                    row.AutoItem().Text(string.Join(" | ", urls)).FontSize(9).FontColor(Colors.Grey.Darken2);
                }
            });

            if (!string.IsNullOrWhiteSpace(proj.Description))
            {
                col.Item().Text(proj.Description).FontSize(9.5f).Italic();
            }

            if (proj.Highlights != null && proj.Highlights.Any())
            {
                foreach (var hl in proj.Highlights)
                {
                    col.Item().Element(c => ComposeBullet(c, hl));
                }
            }
        });
    }

    private static void ComposeEducationItem(IContainer container, EducationDTO edu)
    {
        container.PaddingBottom(6).Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Text(t =>
                {
                    t.Span(edu.Degree).FontFamily("Arial").FontSize(10).Bold();
                    t.Span(" - ").FontSize(10);
                    t.Span(edu.Institution).FontFamily("Arial").FontSize(10).SemiBold();
                    if (!string.IsNullOrWhiteSpace(edu.University) && edu.University != edu.Institution)
                    {
                        t.Span($" ({edu.University})").FontSize(9.5f);
                    }
                });

                var dates = $"{edu.StartDate} - {edu.EndDate}";
                if (!string.IsNullOrWhiteSpace(edu.Cgpa))
                {
                    dates += $" | GPA: {edu.Cgpa}";
                }
                row.AutoItem().Text(dates).FontSize(9).Italic().FontColor(Colors.Grey.Darken2);
            });
        });
    }

    private static void ComposeCertifications(IContainer container, List<CertificationDTO> certs)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.RelativeColumn();
            });

            foreach (var cert in certs)
            {
                table.Cell().Text(t =>
                {
                    t.Span(cert.Name).Bold().FontSize(9.5f);
                    t.Span(" - ").FontSize(9.5f);
                    t.Span(cert.Issuer).FontSize(9.5f);
                    if (!string.IsNullOrWhiteSpace(cert.Date))
                    {
                        t.Span($" ({cert.Date})").Italic().FontSize(9);
                    }
                });
            }
        });
    }

    private static void ComposeBullet(IContainer container, string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        container.PaddingLeft(10).Row(row =>
        {
            row.ConstantItem(10).Text("▪ ").FontSize(8);
            row.RelativeItem().Text(text).FontSize(9.5f).Justify();
        });
    }
}
