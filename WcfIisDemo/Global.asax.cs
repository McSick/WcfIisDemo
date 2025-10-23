using OpenTelemetry;
using OpenTelemetry.Instrumentation.AspNet; // Remove this line as it causes CS0234 and is not needed for OpenTelemetry.AspNet instrumentation
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System;
using System.Web;

namespace WcfIisDemo
{
    public class Global : HttpApplication
    {
        private static TracerProvider _tracerProvider;

        protected void Application_Start(object sender, EventArgs e)
        {
            var apiKey = System.Configuration.ConfigurationManager.AppSettings["Honeycomb.ApiKey"];
            _tracerProvider = Sdk.CreateTracerProviderBuilder()
                .AddSource("WcfIisDemo", "WcfIisDemo.Operation") // our ActivitySources
                .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("WcfIisDemo"))
                .AddAspNetInstrumentation()                      // IIS/ASP.NET request spans
                .AddHttpClientInstrumentation()
                .AddWcfInstrumentation()
                .AddOtlpExporter(otlp =>
                {
                    otlp.Endpoint = new Uri("https://api.honeycomb.io:443/v1/traces");
                    otlp.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
                    otlp.Headers = $"x-honeycomb-team={apiKey}";
                })
                .Build();
        }

        protected void Application_End(object sender, EventArgs e)
        {
            _tracerProvider?.Dispose();
        }
    }
}
