using Business.Mappings;
using InvoiceGenerator.Data;
using InvoiceGenerator.Data.Interfaces;
using InvoiceGenerator.Middleware;
using InvoiceGenerator.Services;
using Mapster;
using MapsterMapper;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Mapster Configuration
MappingConfig.Configure();
builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
// Repository Dependency Injection
builder.Services.AddScoped<IMapper, ServiceMapper>();
builder.Services.AddScoped<IRepository, JsonRepository>();
builder.Services.AddScoped<InvoiceService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder =>
        {
            builder.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500") // Live Server URLs
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Invoice Generator API");
    });
}
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("AllowFrontend");

app.Run();
