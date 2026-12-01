namespace Delivery
{
    // ІНТЕРФЕЙС: правило, що кожна оплата повинна вміти платити
    interface IPayment
    {
        void Pay(double amount);
    }
}
