using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryVsAbstractFactory
{
    internal class PaymentGatewayFactory : IPaymentGatewayFactory
    {
        public static IPaymentGateway Create(string gatewayName)
        {
            if (gatewayName == "RazorPay") return new RazorPayGateway();
            else if (gatewayName == "Stripe") return new StripePayGateway();
            else
                throw new ArgumentException("Unsupported Behaviour!!");
        }

        public IPaymentGateway CreatePaymentGateway()
        {
            throw new NotImplementedException();
        }

        public IPaymentRefund CreateRefundService()
        {
            throw new NotImplementedException();
        }
    }
}
