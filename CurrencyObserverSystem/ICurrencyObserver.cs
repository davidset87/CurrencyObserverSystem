using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyObserverSystem
{
    public interface ICurrencyObserver
    {
        void Update(string currency, double newRate);
    }
}