using System;

namespace Delivery
{
    // Оплата готівкою
    class CashPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine("Оплачено готівкою: " + amount + " грн");
        }
    }
}
