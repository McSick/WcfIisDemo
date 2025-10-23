// TraceActivityExporter.cs
using System;
using System.Diagnostics;
using OpenTelemetry;

public sealed class TraceActivityExporter : BaseExporter<Activity>
{
    public override ExportResult Export(in Batch<Activity> batch)
    {
        foreach (var a in batch)
        {
            Trace.WriteLine($"[OTEL] {a.DisplayName} kind={a.Kind} status={a.Status} {a.StatusDescription}");
            foreach (var tag in a.TagObjects)
                Trace.WriteLine($"    {tag.Key}={tag.Value}");
        }
        return ExportResult.Success;
    }
}
