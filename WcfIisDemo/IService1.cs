using OpenTelemetry.Instrumentation.Wcf;
using System.ServiceModel;

namespace WcfIisDemo
{
    [ServiceContract(Namespace = "urn:wcf-demo")]
    [TelemetryContractBehavior]
    public interface IEchoService
    {
        [OperationContract]
        string Echo(string name);
    }
}
