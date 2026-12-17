using CVPilotAPI.AnalysisControll;
using CVPilotAPI.AnalysisRepository;
using CVPilotAPI.Middleware;
using CVPilotAPI.Repository;
using CVPilotAPI.ResumeAnalyze;
using CVPilotAPI.ResumeService;
using CVPilotAPI.SuggestionRepository;
using CVPilotAPI.SuggetionRepository;
using CVPilotAPI.TextExtractionEngine;
using CVPilotAPI.Validate;
using Microsoft.AspNetCore.RateLimiting;

//Swagger 
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//Swagger Configuration

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddHttpClient();

builder.Services.AddScoped<IResumeAnalyze, ResumeAnalyze>();
builder.Services.AddScoped<IResumeParserService, TextExtracter>();
builder.Services.AddScoped<IResumeService, ResumeService>();

builder.Services.AddScoped<ISuggestionRepository, SuggestionRepository>();
builder.Services.AddScoped<IAnalysisRepository, AnalysisRepository>();
builder.Services.AddScoped<IResumeRepository, ResumeRepository>();
builder.Services.AddScoped<IUserAnalysisRepository, UserAnalysisRepository>();

builder.Services.AddScoped<ValidateToken>();

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173"
            // Add production frontend URL here
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("FixedPolicy", config =>
    {
        config.PermitLimit = 30;
        config.Window = TimeSpan.FromMinutes(1);
        config.QueueLimit = 0;
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("ReactPolicy");

app.UseRateLimiter();

app.UseMiddleware<ValidationMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
