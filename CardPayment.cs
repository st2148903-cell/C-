using System;

namespace Delivery
{
    // Оплата карткою
    class CardPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine("Оплачено карткою: " + amount + " грн");
        }
    }
}
