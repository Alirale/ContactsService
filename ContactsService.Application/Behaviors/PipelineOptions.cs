namespace ContactsService.Application.Behaviors;
public sealed class PipelineOptions
{
    public long SlowRequestThresholdMs { get; set; } = 500;
}