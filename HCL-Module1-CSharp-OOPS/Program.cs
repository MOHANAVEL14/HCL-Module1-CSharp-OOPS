namespace HCL_Module1_CSharp_OOPS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<PaymentProcessor> payments = new List<PaymentProcessor>
            {
                new CreditCardProcessor(5000),
                new PayPalProcessor(2500)
            };
            foreach (PaymentProcessor payment in payments)
            {
                payment.ProcessPayment();
                payment.PrintReceipt();
                Console.WriteLine("----------------------");
            }
        }
    }
}
