using System;
using System.Diagnostics;
using System.ServiceModel;

namespace WcfIisDemo
{
    public class EchoService : IEchoService
    {
        private static readonly ActivitySource S = new ActivitySource("WcfIisDemo");

        public string Echo(string name)
        {
            // Parent span: your operation work
            using (var span = S.StartActivity("Echo:compose-greeting", ActivityKind.Server))
            {
                span?.SetTag("wcf.param.name", name);
                span?.SetTag("component", "echo-service");

                // Add a time-stamped event
                span?.AddEvent(new ActivityEvent("validating-input"));

                if (string.IsNullOrWhiteSpace(name))
                {
                    // Record an error on the span (shows clearly in Honeycomb)
                    var ex = new ArgumentException("name cannot be empty");
                    span?.AddException(ex);
                    span?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    throw ex;
                }

                // Child span: simulate a dependency call (DB, HTTP, etc.)
                using (var child = S.StartActivity("dep:formatting-service", ActivityKind.Internal))
                {
                    child?.SetTag("dep.kind", "inproc");
                    child?.AddEvent(new ActivityEvent("formatting-begin"));

                    // pretend to do work
                    System.Threading.Thread.Sleep(20);

                    child?.AddEvent(new ActivityEvent("formatting-end"));
                }

                var msg = $"Hello, {name}! time={DateTime.UtcNow:O}";
                span?.SetTag("result.length", msg.Length);
                span?.SetStatus(ActivityStatusCode.Ok);
         
                return msg;
            }
        }
    }
}
