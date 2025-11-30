using System;

namespace TDDMicroExercises.TelemetrySystem;

public class Connection
{
    private readonly Random _connectionEventsSimulator = new(42);
    private bool _onlineStatus;

    public virtual bool OnlineStatus
    {
        set => _onlineStatus = value;
        get => _onlineStatus;
    }

    public virtual void Connect(string telemetryServerConnectionString)
    {
        if (string.IsNullOrEmpty(telemetryServerConnectionString))
            throw new ArgumentNullException();

        // simulate the operation on a real modem
        var success = _connectionEventsSimulator.Next(1, 10) <= 8;

        _onlineStatus = success;
    }

    public virtual void Disconnect()
        => _onlineStatus = false;

    public virtual void EstablishConnection()
    {
        Disconnect();

        RetryUntilException(() => Connect(TelemetryClient.DiagnosticChannelConnectionString), 3);
    }

    private void RetryUntilException(Action connect, int retryLeft)
    {
        while (OnlineStatus == false &&
               retryLeft > 0)
        {
            connect();
            retryLeft -= 1;
        }

        if (OnlineStatus == false)
            throw new Exception("Unable to connect.");
    }
}