using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryVsAbstractFactory
{
    internal class StripePaymentGatewayFactory : IPaymentGatewayFactory
    {
        public IPaymentGateway CreatePaymentGateway()
        {
            return new StripePayGateway();
        }

        public IPaymentRefund CreateRefundService()
        {
            return new StripePayRefund();
        }
    }
}
