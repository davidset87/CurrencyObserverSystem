using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyObserverSystem
{
    public class CurrencyExchange
    {
        private Dictionary<string, double> _exchangeRates = new Dictionary<string, double>();
        private Dictionary<string, List<ICurrencyObserver>> _currencySubscribers = new Dictionary<string, List<ICurrencyObserver>>();

        public CurrencyExchange()
        {
            
            _exchangeRates["EUR"] = 4.50;
            _exchangeRates["USD"] = 4.20;
            _exchangeRates["GBP"] = 5.10;
            _exchangeRates["CHF"] = 4.80;

            Console.WriteLine("Currency Exchange created with initial rates:");
            foreach (var rate in _exchangeRates)
            {
                Console.WriteLine($"  {rate.Key}: {rate.Value}");
                _currencySubscribers[rate.Key] = new List<ICurrencyObserver>();
            }
        }

        
        public void RegisterObserver(string currency, ICurrencyObserver observer)
        {
            if (!_currencySubscribers.ContainsKey(currency))
            {
                _currencySubscribers[currency] = new List<ICurrencyObserver>();
            }

            if (!_currencySubscribers[currency].Contains(observer))
            {
                _currencySubscribers[currency].Add(observer);
                Console.WriteLine($"{observer.GetType().Name} registered for {currency} notifications");
            }
        }

        
        public void UnregisterObserver(string currency, ICurrencyObserver observer)
        {
            if (_currencySubscribers.ContainsKey(currency) && _currencySubscribers[currency].Contains(observer))
            {
                _currencySubscribers[currency].Remove(observer);
                Console.WriteLine($"{observer.GetType().Name} unregistered from {currency} notifications");
            }
        }

       
        private void NotifyObservers(string currency)
        {
            if (_currencySubscribers.ContainsKey(currency))
            {
                Console.WriteLine($"Notifying {_currencySubscribers[currency].Count} observers about {currency} rate change...");
                foreach (var observer in _currencySubscribers[currency])
                {
                    observer.Update(currency, _exchangeRates[currency]);
                }
            }
        }

       
        public void UpdateRate(string currency, double newRate)
        {
            if (_exchangeRates.ContainsKey(currency))
            {
                double oldRate = _exchangeRates[currency];
                _exchangeRates[currency] = newRate;

                Console.WriteLine($"\n💱 {currency} rate updated: {oldRate} → {newRate}");
                NotifyObservers(currency);
            }
            else
            {
                Console.WriteLine($"Currency {currency} not found!");
            }
        }

       
        public void DisplayAllRates()
        {
            Console.WriteLine("\n📊 Current Exchange Rates:");
            foreach (var rate in _exchangeRates)
            {
                Console.WriteLine($"  {rate.Key}: {rate.Value}");
            }
        }
    }
}