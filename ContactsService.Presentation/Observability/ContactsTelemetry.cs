using System.Diagnostics.Metrics;

namespace ContactsService.Presentation.Observability;

public static class ContactsTelemetry
{
    public const string ServiceName = "ContactsService";
    private static readonly Meter Meter = new(ServiceName);
    static ContactsTelemetry() => Meter.CreateObservableGauge("contactsservice.up", () => 1);
}