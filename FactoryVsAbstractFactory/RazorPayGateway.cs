using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryVsAbstractFactory
{
    public class RazorPayGateway : IPaymentGateway
    {
        public RazorPayGateway() { }
        public void Pay(decimal amount) => Console.WriteLine($"RazorPay payment of {amount}");
    }
}
