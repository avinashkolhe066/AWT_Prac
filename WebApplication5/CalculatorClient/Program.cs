using System;
using System.ServiceModel;

namespace CalculatorClient
{
    [ServiceContract]
    public interface ICalculatorService
    {
        [OperationContract]
        int Add(int a, int b);
    }

    class Program
    {
        static void Main(string[] args)
        {
            var binding = new BasicHttpBinding();
            var endpoint = new EndpointAddress("http://localhost:8733/CalculatorService/CalculatorService.svc");
            var channelFactory = new ChannelFactory<ICalculatorService>(binding, endpoint);
            ICalculatorService proxy = channelFactory.CreateChannel();

            int result = proxy.Add(5, 7);
            Console.WriteLine("5 + 7 = " + result);

            ((IClientChannel)proxy).Close();
            channelFactory.Close();
        }
    }
}
