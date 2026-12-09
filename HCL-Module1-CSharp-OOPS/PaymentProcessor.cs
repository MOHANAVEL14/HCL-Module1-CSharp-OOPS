using System;
using System.Collections.Generic;
using System.Text;

namespace HCL_Module1_CSharp_OOPS
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }

        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }

        public abstract void ProcessPayment();

        public void PrintReceipt()
        {
            Console.WriteLine($"Payment Receipt: Rs.{Amount}");
        }
    }
}
