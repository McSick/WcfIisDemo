using System.ServiceModel;

namespace WcfIisDemo
{
    [ServiceContract(Namespace = "urn:wcf-demo")]
    public interface IEchoService
    {
        [OperationContract]
        string Echo(string name);
    }
}
