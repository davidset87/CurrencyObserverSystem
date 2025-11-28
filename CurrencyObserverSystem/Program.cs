using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyObserverSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CURRENCY EXCHANGE NOTIFICATION SYSTEM ===");
            Console.WriteLine("Initializing system...\n");

            
            CurrencyExchange exchange = new CurrencyExchange();

            Console.WriteLine("\n" + new string('=', 60));

           
            Console.WriteLine("\nCreating observers...");
            MobileAppNotifier mobileUser1 = new MobileAppNotifier("John");
            MobileAppNotifier mobileUser2 = new MobileAppNotifier("Anna");
            DesktopAppNotifier desktopApp1 = new DesktopAppNotifier("FinancePro");
            DesktopAppNotifier desktopApp2 = new DesktopAppNotifier("TraderMaster");

            Console.WriteLine("\n" + new string('=', 60));

            
            Console.WriteLine("\n🔔 Setting up subscriptions...");

            
            mobileUser1.SubscribeToCurrency(exchange, "EUR");
            mobileUser1.SubscribeToCurrency(exchange, "USD");

            
            mobileUser2.SubscribeToCurrency(exchange, "GBP");
            mobileUser2.SubscribeToCurrency(exchange, "CHF");

            
            desktopApp1.SubscribeToCurrency(exchange, "EUR");
            desktopApp1.SubscribeToCurrency(exchange, "USD");
            desktopApp1.SubscribeToCurrency(exchange, "GBP");

            
            desktopApp2.SubscribeToCurrency(exchange, "USD");

            Console.WriteLine("\n" + new string('=', 60));

            
            Console.WriteLine("\n💹 TEST 1: Changing EUR rate");
            exchange.UpdateRate("EUR", 4.55);

            Console.WriteLine("\n" + new string('=', 60));

            Console.WriteLine("\n💹 TEST 2: Changing USD rate");
            exchange.UpdateRate("USD", 4.25);

            Console.WriteLine("\n" + new string('=', 60));

            Console.WriteLine("\n💹 TEST 3: Changing GBP rate");
            exchange.UpdateRate("GBP", 5.15);

            Console.WriteLine("\n" + new string('=', 60));

            
            exchange.DisplayAllRates();

            Console.WriteLine("\n" + new string('=', 60));

            
            Console.WriteLine("\n🚫 TEST: Unsubscribing John from USD");
            mobileUser1.UnsubscribeFromCurrency(exchange, "USD");

            Console.WriteLine("\n💹 Changing USD rate again (John shouldn't get notification)");
            exchange.UpdateRate("USD", 4.30);

            Console.WriteLine("\n" + new string('=', 60));

            
            Console.WriteLine("\n🚨 TEST: High rate alert");
            exchange.UpdateRate("GBP", 5.50);

            Console.WriteLine("\n" + new string('=', 60));

            
            exchange.DisplayAllRates();

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("System test completed! Press any key to exit...");
            Console.ReadKey();
        }
    }
}