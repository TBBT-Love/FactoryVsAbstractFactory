using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryVsAbstractFactory
{
    internal class StripePayGateway : IPaymentGateway
    {
        public StripePayGateway() { }
        public void Pay(decimal amount) => Console.WriteLine($"Stripe payment of {amount}");
    }
}
