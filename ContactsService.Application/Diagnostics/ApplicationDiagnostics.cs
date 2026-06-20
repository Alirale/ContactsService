using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace ContactsService.Application.Diagnostics;

public static class ApplicationDiagnostics
{
    public const string Name = "ContactsService.Application";

    public static readonly ActivitySource ActivitySource = new(Name);

    private static readonly Meter Meter = new(Name);

    public static readonly Counter<long> RequestsTotal =
        Meter.CreateCounter<long>("contactsservice.requests", unit: "{request}");

    public static readonly Histogram<double> RequestDuration =
        Meter.CreateHistogram<double>("contactsservice.request.duration", unit: "ms");

    public static readonly Counter<long> ContactsCreated = Meter.CreateCounter<long>("contacts.created");
    public static readonly Counter<long> ContactsUpdated = Meter.CreateCounter<long>("contacts.updated");
    public static readonly Counter<long> ContactsDeleted = Meter.CreateCounter<long>("contacts.deleted");
}