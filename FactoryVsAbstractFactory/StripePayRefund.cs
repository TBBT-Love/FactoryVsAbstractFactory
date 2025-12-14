using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryVsAbstractFactory
{
    internal class StripePayRefund : IPaymentRefund
    {
        public void refund(string transactionID)
           => Console.WriteLine($"Stripe refund of {transactionID}");
    }
}
