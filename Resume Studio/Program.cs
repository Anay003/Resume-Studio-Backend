using FluentValidation;
using QuestPDF.Infrastructure;
using Serilog;
using Resume_Studio.Interfaces;
using Resume_Studio.Services;
using Resume_Studio.Validators;
using Resume_Studio.Utilities;
using Resume_Studio.AI.Models;
using Resume_Studio.AI.Clients;
using Resume_Studio.AI.Agents;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration));

// Register QuestPDF License
QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
builder.Services.AddControllers();

// Configure CORS for Angular frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://resume-studio-frontend-azure.vercel.app")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Custom Services and Repositories
builder.Services.AddSingleton<IResumeRepository, InMemoryResumeRepository>();
builder.Services.AddTransient<IPdfService, QuestPdfService>();
builder.Services.AddTransient<IResumeParserService, PdfPigResumeParserService>();

// Register AI Clients & Options
builder.Services.Configure<NvidiaOptions>(builder.Configuration.GetSection("NvidiaAI"));
builder.Services.AddHttpClient<INvidiaClient, NvidiaClient>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(5);
});
builder.Services.AddTransient<ISummaryAgent, SummaryAgent>();
builder.Services.AddTransient<IResumeParserAgent, ResumeParserAgent>();
builder.Services.AddTransient<IBulletAgent, BulletAgent>();
builder.Services.AddTransient<IJobMatchAgent, JobMatchAgent>();
builder.Services.AddTransient<IATSReviewAgent, ATSReviewAgent>();
builder.Services.AddTransient<IRoadmapAgent, RoadmapAgent>();

// Register Validators
builder.Services.AddValidatorsFromAssemblyContaining<ResumeDataValidator>();

var app = builder.Build();

// Global Exception Handler Middleware
app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
