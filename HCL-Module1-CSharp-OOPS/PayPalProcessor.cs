using System;
using System.Collections.Generic;
using System.Text;

namespace HCL_Module1_CSharp_OOPS
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Login Verification Successful.");
            Console.WriteLine($"Processing PayPal Payment: Rs.{Amount}");
        }
    }
}
