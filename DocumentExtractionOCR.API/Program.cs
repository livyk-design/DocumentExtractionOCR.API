using DocumentExtractionOCR.API.Application.Validation;
using DocumentExtractionOCR.API.Infrastructure.DocumentProcessing;
using DocumentExtractionOCR.API.Infrastructure.Export;
using DocumentExtractionOCR.API.Infrastructure.JSON;
using DocumentExtractionOCR.API.Infrastructure.Monitoring;
using DocumentExtractionOCR.API.Infrastructure.Storage;
using DocumentExtractionOCR.API.Infrastructure.TesseractProcesses;
using DocumentExtractionOCR.API.Interfaces;
using DocumentExtractionOCR.API.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuring the logger once in the project
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/DocumentExtractionOCR-.log",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Register API support
builder.Services.AddControllers();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"JWT FAILED : {context.Exception.Message}");

                return Task.CompletedTask;
            },

            OnTokenValidated = context =>
            {
                Console.WriteLine("JWT VALIDATED");

                foreach (var claim in context.Principal!.Claims)
                {
                    Console.WriteLine(
                        $"CLAIM: {claim.Type} = {claim.Value}");
                }

                return Task.CompletedTask;
            },

            OnMessageReceived = context =>
            {
                Console.WriteLine($"Authroization header: {context.Request.Headers.Authorization}");

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanProcessDocuments", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("permission", "documents.process");
    });

// Register your services

// Configuration
builder.Services.AddSingleton<ConfigService>();

// Document Processing
builder.Services.AddScoped<DocumentService>();
builder.Services.AddSingleton<IPdfTextExtractor, PdfPigTextExtractor>();
builder.Services.AddScoped<IOcrProcessor, DocumentProcessor>();
builder.Services.AddScoped<OcrService>();
builder.Services.AddScoped<DataExtractionService>();
builder.Services.AddScoped<ExtractionDefintitionService>();

//File Storage
builder.Services.AddScoped<IFileStorageService, FileStorageService>();

//File security and validation
builder.Services.AddSingleton<FileUploadValidator>();
builder.Services.AddSingleton<FileTypeDetector>();

// Resource monitoring
// Register as a Singleton so the resource monitor keeps its current parallelism setting between checks instead of resetting for each request
builder.Services.AddSingleton<ISystemResourceMonitor, SystemResourceMonitor>();

// Exporting
builder.Services.AddScoped<DataExportService>();
builder.Services.AddScoped<IDataExporter, CsvExporter>();
builder.Services.AddScoped<IDataExporter, XmlExcelExporter>();
builder.Services.AddScoped<ExportFileManager>();

// Swagger for testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Enable swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseHsts();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
