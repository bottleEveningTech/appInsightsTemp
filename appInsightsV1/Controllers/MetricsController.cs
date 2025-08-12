using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.ApplicationInsights;

namespace MetricsDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        private static readonly List<MetricEntry> Metrics = new();
        private readonly TelemetryClient _telemetryClient;

        public MetricsController(TelemetryClient telemetryClient)
        {
            _telemetryClient = telemetryClient;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(Metrics);

        [HttpPost]
        public IActionResult Add([FromBody] MetricEntry entry)
        {
            entry.Id = Metrics.Count + 1;
            entry.Timestamp = DateTime.UtcNow;
            Metrics.Add(entry);

            // Track metric using Application Insights API (local only)
            _telemetryClient.GetMetric(entry.Name).TrackValue(entry.Value);

            return Ok(entry);
        }
    }

    public class MetricEntry
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public double Value { get; set; }
        public DateTime Timestamp { get; set; }
    }
    public class Metric
    {
        public string Name { get; set; } = default!;
        public double Value { get; set; }
        public DateTime Timestamp { get; set; }
    }
}