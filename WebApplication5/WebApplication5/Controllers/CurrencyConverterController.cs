using System;
using System.ServiceModel;
using System.Web.Mvc;

namespace WebApplication5.Controllers
{
    public class CurrencyConverterController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(double dollar)
        {
            double inr = 0;
            try
            {
                var binding = new BasicHttpBinding();
                var endpoint = new EndpointAddress("http://localhost:8733/CurrencyConverterService/CurrencyConverterService.svc");
                var channelFactory = new ChannelFactory<ICurrencyConverterService>(binding, endpoint);
                var proxy = channelFactory.CreateChannel();
                inr = proxy.DollarToInr(dollar);
                ((IClientChannel)proxy).Close();
                channelFactory.Close();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            ViewBag.Result = inr;
            ViewBag.Dollar = dollar;
            return View();
        }
    }

    [ServiceContract]
    public interface ICurrencyConverterService
    {
        [OperationContract]
        double DollarToInr(double dollar);
    }
}
