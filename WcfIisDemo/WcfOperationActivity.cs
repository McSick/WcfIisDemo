using System;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;

namespace WcfIisDemo
{
    public class OperationActivityDispatchInspector : IDispatchMessageInspector
    {
        private static readonly ActivitySource Source = new ActivitySource("WcfIisDemo.Operation");

        public object AfterReceiveRequest(ref Message request, IClientChannel channel, InstanceContext instanceContext)
        {
            var opName = OperationContext.Current?.IncomingMessageHeaders?.Action ?? "unknown";
            var activity = Source.StartActivity(opName, ActivityKind.Server);

            if (activity != null)
            {
                activity.SetTag("wcf.soap.action", opName);
                activity.SetTag("net.peer.ip", OperationContext.Current?.IncomingMessageProperties[RemoteEndpointMessageProperty.Name] is RemoteEndpointMessageProperty rep ? rep.Address : null);
                activity.SetTag("wcf.listener.uri", OperationContext.Current?.IncomingMessageHeaders?.To?.ToString());
            }

            // Keep activity in request scope
            return activity;
        }

        public void BeforeSendReply(ref Message reply, object correlationState)
        {
            if (correlationState is Activity activity)
            {
                activity.SetTag("wcf.reply.isFault", reply.IsFault);
                activity.Dispose();
            }
        }
    }
}
