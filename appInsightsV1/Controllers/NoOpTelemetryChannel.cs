
using Microsoft.ApplicationInsights.Channel;

public class NoOpTelemetryChannel : ITelemetryChannel
{
    public void Send(ITelemetry item) { /* Do nothing */ }
    public void Flush() { }
    public bool? DeveloperMode { get; set; }
    public string EndpointAddress { get; set; }
    public void Dispose() { }
}