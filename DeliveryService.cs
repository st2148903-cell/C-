using System;
using System.Collections.Generic;

namespace Delivery
{
    // СЛУЖБА ДОСТАВКИ: уся логіка тут
    class DeliveryService
    {
        List<Transport> transports = new List<Transport>(); // весь транспорт
        List<Order> activeOrders = new List<Order>(); // активні замовлення
        List<Order> history = new List<Order>(); // історія доставок

        // Додати транспорт
        public void AddTransport(Transport transport)
        {
            transports.Add(transport);
        }

        // Показати вартість доставки кожним транспортом, який може взяти замовлення
        public void ShowCosts(Order order)
        {
            Console.WriteLine("Замовлення №" + order.Number + " " + order.Description + ":");
            foreach (Transport t in transports)
            {
                if (t.CanTake(order))
                {
                    Console.WriteLine("  " + t.Name + ": " + t.CalculateCost(order) + " грн");
                }
            }
        }

        // Призначити замовлення на транспорт
        public void Assign(Order order, Transport transport)
        {
            if (transport.IsBusy)
            {
                Console.WriteLine("Не вийшло: " + transport.Name + " зайнятий");
            }
            else if (!transport.CanTake(order))
            {
                Console.WriteLine("Не вийшло: " + transport.Name + " не може взяти замовлення №" + order.Number);
            }
            else
            {
                transport.IsBusy = true; // транспорт тепер зайнятий
                activeOrders.Add(order); // замовлення стає активним
                Console.WriteLine("Замовлення №" + order.Number + " призначено на " + transport.Name);
            }
        }

        // Доставити замовлення
        public void Deliver(Order order, Transport transport, IPayment payment)
        {
            if (!activeOrders.Contains(order))
            {
                Console.WriteLine("Замовлення №" + order.Number + " не є активним");
            }
            else
            {
                payment.Pay(transport.CalculateCost(order)); // оплата
                transport.IsBusy = false; // транспорт вільний
                activeOrders.Remove(order); // прибрали з активних
                history.Add(order); // додали в історію
                Console.WriteLine("Замовлення №" + order.Number + " доставлено");
            }
        }

        // Вивести активні замовлення та історію
        public void PrintAll()
        {
            Console.WriteLine("--- Активні замовлення ---");
            foreach (Order o in activeOrders)
            {
                Console.WriteLine("№" + o.Number + " " + o.Description);
            }

            Console.WriteLine("--- Історія доставок ---");
            foreach (Order o in history)
            {
                Console.WriteLine("№" + o.Number + " " + o.Description);
            }
        }
    }
}
