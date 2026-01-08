using System.ServiceModel;

namespace WebApplication5
{
    [ServiceContract]
    public interface ICurrencyConverterService
    {
        [OperationContract]
        double DollarToInr(double dollar);
    }
}