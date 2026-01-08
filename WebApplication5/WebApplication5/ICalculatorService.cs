using System.ServiceModel;

namespace WebApplication5
{
    [ServiceContract]
    public interface ICalculatorService
    {
        [OperationContract]
        int Add(int a, int b);
    }
}