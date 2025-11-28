using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyObserverSystem
{
    public class DesktopAppNotifier : ICurrencyObserver
    {
        private string _appName;

        public DesktopAppNotifier(string appName)
        {
            _appName = appName;
        }

        public void Update(string currency, double newRate)
        {
            Console.WriteLine($"🖥️  {_appName} Desktop Notification: {currency} = {newRate}");

            
            Console.WriteLine($"   📈 Chart updated for {currency}");
            Console.WriteLine($"   💹 Historical data analyzed");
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