namespace TDDMicroExercises.TelemetrySystem;

public class TelemetryDiagnosticControls
{
    private readonly TelemetryClient _telemetryClient;

    public TelemetryDiagnosticControls(TelemetryClient telemetryClient)
        => _telemetryClient = telemetryClient;

    public string DiagnosticInfo { get; set; } = string.Empty;

    public void CheckTransmission()
    {
        DiagnosticInfo = string.Empty;

        _telemetryClient.Send(TelemetryClient.DiagnosticMessage);
        DiagnosticInfo = _telemetryClient.Receive();
    }
}