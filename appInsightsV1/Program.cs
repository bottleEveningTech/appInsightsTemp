using MetricsDemo.Controllers;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.ApplicationInsights.Channel;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddSingleton<List<Metric>>(new List<Metric>());

// Add Application Insights with a no-op channel
builder.Services.AddSingleton<ITelemetryChannel, NoOpTelemetryChannel>();
builder.Services.AddApplicationInsightsTelemetry(options =>
{
    // No connection string or instrumentation key
    options.EnableAdaptiveSampling = false;
});

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();

app.Run();