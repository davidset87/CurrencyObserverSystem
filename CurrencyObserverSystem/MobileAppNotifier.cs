using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyObserverSystem
{
    public class MobileAppNotifier : ICurrencyObserver
    {
        private string _userName;

        public MobileAppNotifier(string userName)
        {
            _userName = userName;
        }

        public void Update(string currency, double newRate)
        {
            Console.WriteLine($"📱 Mobile Alert for {_userName}: {currency} rate is now {newRate}");

            
            if (newRate > 5.0)
            {
                Console.WriteLine($"   ⚠️  High rate alert for {currency}!");
            }
            else if (newRate < 4.0)
            {
                Console.WriteLine($"   💰 Good rate opportunity for {currency}!");
            }
        }

        public void SubscribeToCurrency(CurrencyExchange exchange, string currency)
        {
            exchange.RegisterObserver(currency, this);
        }

        public void UnsubscribeFromCurrency(CurrencyExchange exchange, string currency)
        {
            exchange.UnregisterObserver(currency, this);
        }
    }
}