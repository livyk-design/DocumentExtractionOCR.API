using DocumentExtractionOCR.API.Interfaces;
using DocumentExtractionOCR.API.Service;
using DocumentExtractionOCR.API.Service.JSON;
using DocumentExtractionOCR.API.Service.TesseractProcesses;

var builder = WebApplication.CreateBuilder(args);

//Register API support
builder.Services.AddControllers();

//Register your services
builder.Services.AddSingleton<ConfigService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IOcrProcessor, DocumentProcessor>();
builder.Services.AddScoped<OcrService>();
builder.Services.AddScoped<DataExtractionService>();
builder.Services.AddScoped<ExtractionDefintitionService>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<DocumentProcessor>();
builder.Services.AddScoped<ConfigService>();
builder.Services.AddScoped<ICsvService, CsvService>();

//Swagger for testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//Enable swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
