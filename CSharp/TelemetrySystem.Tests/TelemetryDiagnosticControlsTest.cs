using System;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace TDDMicroExercises.TelemetrySystem.Tests;

/// <summary>
///     write the unit tests for the TelemetryDiagnosticControls class. The responsibility of the
///     TelemetryDiagnosticControls class is to establish a connection to the telemetry server (through the
///     TelemetryClient), send a diagnostic request and successfully receive the response that contains the diagnostic
///     info. The TelemetryClient class provided for the exercise fakes the behaviour of the real TelemetryClient class,
///     and can respond with either the diagnostic information or a random sequence. The real TelemetryClient class would
///     connect and communicate with the telemetry server via tcp/ip.
/// </summary>
public class TelemetryDiagnosticControlsTest
{
    [Fact]
    public void CheckTransmission_should_send_a_diagnostic_message_and_receive_a_status_message_response()
    {
        // Arrange
        var telemetryConnection = Substitute.ForPartsOf<Connection>();
        telemetryConnection.OnlineStatus.Returns(true);

        var telemetryClient = Substitute.ForPartsOf<TelemetryClient>(telemetryConnection);

        var telemetryDiagnosticControls = new TelemetryDiagnosticControls(telemetryClient);

        // Act
        telemetryDiagnosticControls.CheckTransmission();

        telemetryClient.Received(1).Send(TelemetryClient.DiagnosticMessage);
        telemetryClient.Received(1).Receive();
    }

    [Fact]
    public void CheckTransmission_should_retry_connection_3_time_before_exception()
    {
        // Arrange
        var telemetryConnection = Substitute.ForPartsOf<Connection>();
        telemetryConnection.OnlineStatus.Returns(false);

        var telemetryClient = Substitute.ForPartsOf<TelemetryClient>(telemetryConnection);

        var telemetryDiagnosticControls = new TelemetryDiagnosticControls(telemetryClient);

        // Act
        var act = () => telemetryDiagnosticControls.CheckTransmission();

        // Assert
        act.Should()
            .ThrowExactly<Exception>()
            .WithMessage("Unable to connect.");

        telemetryConnection.Received(3).Connect(Arg.Any<string>());
    }
}