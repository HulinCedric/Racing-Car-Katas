using System;

namespace TDDMicroExercises.TelemetrySystem;

public class TelemetryClient
{
    public const string DiagnosticMessage = "AT#UD";
    private readonly Connection _connection;

    private readonly Random _randomMessageSimulator = new(42);

    private string _diagnosticMessageResult = string.Empty;

    public TelemetryClient(Connection connection)
        => _connection = connection;

    public virtual void Send(string message)
    {
        _connection.EstablishConnection();
        
        if (string.IsNullOrEmpty(message))
            throw new ArgumentNullException();

        if (message == DiagnosticMessage)
        {
            // simulate a status report
            _diagnosticMessageResult =
                "LAST TX rate................ 100 MBPS\r\n" +
                "HIGHEST TX rate............. 100 MBPS\r\n" +
                "LAST RX rate................ 100 MBPS\r\n" +
                "HIGHEST RX rate............. 100 MBPS\r\n" +
                "BIT RATE.................... 100000000\r\n" +
                "WORD LEN.................... 16\r\n" +
                "WORD/FRAME.................. 511\r\n" +
                "BITS/FRAME.................. 8192\r\n" +
                "MODULATION TYPE............. PCM/FM\r\n" +
                "TX Digital Los.............. 0.75\r\n" +
                "RX Digital Los.............. 0.10\r\n" +
                "BEP Test.................... -5\r\n" +
                "Local Rtrn Count............ 00\r\n" +
                "Remote Rtrn Count........... 00";
        }

        // here should go the real Send operation
    }

    public virtual string Receive()
    {
        _connection.EstablishConnection();

        string message;

        if (string.IsNullOrEmpty(_diagnosticMessageResult) == false)
        {
            message = _diagnosticMessageResult;
            _diagnosticMessageResult = string.Empty;
        }
        else
        {
            // simulate a received message
            message = string.Empty;
            var messageLenght = _randomMessageSimulator.Next(50, 110);
            for (var i = messageLenght; i >= 0; --i)
                message += (char)_randomMessageSimulator.Next(40, 126);
        }

        return message;
    }

    internal const string DiagnosticChannelConnectionString = "*111#";
}