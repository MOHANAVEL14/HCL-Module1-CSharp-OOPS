using System;
using System.Collections.Generic;
using System.Text;

namespace HCL_Module1_CSharp_OOPS
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Authorization Successful.");
            Console.WriteLine($"Processing Credit Card Payment: Rs.{Amount}");
        }
    }
}
