namespace Delivery
{
    // ВЕЛОСИПЕД
    class Bike : Transport
    {
        public Bike()
        {
            Name = "Велосипед";
            MaxWeight = 10;
        }

        public override double CalculateCost(Order order)
        {
            return 20 + 5 * order.Distance;
        }

        // Тільки велосипед перевизначає CanTake: перевіряє вагу І відстань
        public override bool CanTake(Order order)
        {
            if (order.Weight <= MaxWeight && order.Distance <= 10)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
