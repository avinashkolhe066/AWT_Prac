namespace WebApplication5
{
    public class CurrencyConverterService : ICurrencyConverterService
    {
        public double DollarToInr(double dollar)
        {
            double rate = 83.0; // Example conversion rate
            return dollar * rate;
        }
    }
}