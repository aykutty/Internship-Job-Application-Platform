using System.Globalization;
using api.Configurations;
using api.Data;
using api.Repository;
using api.Repository.Impl;
using api.Services;
using api.Services.Impl;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

// Register database context
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure file upload limits
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 25 * 1024 * 1024; 
});

// Register application services
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IMailService, MailService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IInternshipApplicationService, InternshipApplicationService>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddHttpClient<IRecaptchaService, RecaptchaService>();
builder.Services.Configure<MailOptions>(
    builder.Configuration.GetSection("MailOptions")
);

// Register repository
builder.Services.AddScoped<IApplicationFormRepository, ApplicationFormRepository>();

// Culture info for GPA format
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseStaticFiles();
app.MapControllers();
app.Run();

