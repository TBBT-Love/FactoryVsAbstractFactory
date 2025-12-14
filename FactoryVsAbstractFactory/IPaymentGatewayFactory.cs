using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryVsAbstractFactory
{
    public interface IPaymentGatewayFactory
    {
        IPaymentGateway CreatePaymentGateway();
        IPaymentRefund CreateRefundService();
    }
}
