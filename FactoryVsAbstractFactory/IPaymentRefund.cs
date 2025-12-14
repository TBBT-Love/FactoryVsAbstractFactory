using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryVsAbstractFactory
{
    public interface IPaymentRefund
    {
        void refund(string transactionID);
    }
}
