using System;

namespace Delivery
{
    // ГОЛОВНИЙ КЛАС: звідси починається програма
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Створюємо службу доставки і три види транспорту
            DeliveryService service = new DeliveryService();
            Bike bike = new Bike();
            Car car = new Car();
            Truck truck = new Truck();
            service.AddTransport(bike);
            service.AddTransport(car);
            service.AddTransport(truck);

            // 2. Створюємо замовлення: номер, опис, вага (кг), відстань (км)
            Order order1 = new Order(1, "Квіти", 1, 4);          // підходить усім
            Order order2 = new Order(2, "Холодильник", 60, 7);   // для велосипеда завелике
            Order order3 = new Order(3, "Ноутбук", 2, 30);       // для велосипеда задалеко
            Order order4 = new Order(4, "Меблі", 500, 12);       // тільки вантажівка

            // 3. Показуємо вартість доставки
            Console.WriteLine("--- Вартість доставки ---");
            service.ShowCosts(order1);
            service.ShowCosts(order2);
            service.ShowCosts(order3);
            service.ShowCosts(order4);

            // 4. Призначаємо замовлення на транспорт
            Console.WriteLine("--- Призначення ---");
            service.Assign(order1, bike);   // успішно
            service.Assign(order2, bike);   // велосипед уже зайнятий
            service.Assign(order4, car);    // авто не візьме 500 кг
            service.Assign(order4, truck);  // успішно

            service.PrintAll();

            // 5. Доставляємо замовлення
            Console.WriteLine("--- Доставка ---");
            service.Deliver(order1, bike, new CardPayment());   // оплата карткою
            service.Deliver(order4, truck, new CashPayment());  // оплата готівкою
            service.Deliver(order3, car, new CardPayment());    // замовлення не було призначене

            // 6. Велосипед знову вільний: перевіряємо
            Console.WriteLine("--- Велосипед знову вільний ---");
            service.Assign(order3, bike);  // вільний, але 30 км - забагато
            service.Assign(order2, car);   // успішно

            service.PrintAll();
        }
    }
}
