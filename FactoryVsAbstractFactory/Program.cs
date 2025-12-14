// See https://aka.ms/new-console-template for more information
using FactoryVsAbstractFactory;

Console.WriteLine("Hello, World!");


//var gateway = PaymentGatewayFactory.Create("Stripe");
//gateway.Pay(1000);

IPaymentGatewayFactory factory = new StripePaymentGatewayFactory();
factory.CreatePaymentGateway().Pay(1000);
factory.CreateRefundService().refund("SAMPLE TRANSACTION ID");
