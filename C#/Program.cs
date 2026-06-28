using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TollFeeCalculator;

var builder = WebApplication.CreateBuilder(args);

var localhostAddress = builder.Configuration.GetValue<string>("Localhost:Address") ?? "localhost";
var localhostPort = builder.Configuration.GetValue<int?>("Localhost:Port") ?? 5000;
var eventLogSource = builder.Configuration.GetValue<string>("EventLog:Source") ?? "TollFeeLogger";
var eventLogName = builder.Configuration.GetValue<string>("EventLog:LogName") ?? "Application";

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TollCalculator>();
builder.Services.AddSingleton<IEventLogService>(_ => new EventLogService(eventLogSource, eventLogName));

// Configure logging. Event Log provider is supported on Windows.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.WebHost.UseUrls($"http://{localhostAddress}:{localhostPort}");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
