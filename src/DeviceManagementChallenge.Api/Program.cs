using DeviceManagementChallenge.Api.Endpoints;
using DeviceManagementChallenge.Api.Infrastructure;
using DeviceManagementChallenge.Application.DependencyInjection;
using DeviceManagementChallenge.Infrastructure.DependencyInjection;

using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("DeviceDatabase")
    ?? throw new InvalidOperationException("Connection string 'DeviceDatabase' was not found."));

var app = builder.Build();

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();

app.MapOpenApi();
app.MapHealthChecks("/health");
app.MapDeviceEndpoints();

if (builder.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    await app.Services.MigrateDatabaseAsync();
}

app.Run();

public partial class Program;
