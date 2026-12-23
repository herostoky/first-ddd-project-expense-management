using ExpenseManagement.Api.Configurations;
using Serilog;
using Serilog.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Configure logger
// TODO: configure logger from AppSettings.json & move to extension methods
var logger = Log.Logger = new LoggerConfiguration()
.Enrich.FromLogContext()
.CreateLogger();

var appLogger = new SerilogLoggerFactory(logger)
    .CreateLogger<Program>();

// .NET Aspire service defaults (OpenTelemetry, health checks, service discovery, resilience)
builder.AddServiceDefaults();

builder.Services.AddServiceConfigurations(builder, appLogger);

var app = builder.Build();

app.MapDefaultEndpoints();

app.Configure();

app.Run();

// TODO: update editors config : 1. Var only if type is explicit, 2. error when no method summary in every project

// Make the implicit Program class public so functional tests can reference the Api host.
public partial class Program;
