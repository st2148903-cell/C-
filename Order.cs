namespace Delivery
{
    // ЗАМОВЛЕННЯ
    class Order
    {
        public int Number;
        public string Description;
        public double Weight;
        public double Distance;

        // Конструктор: записує дані замовлення
        public Order(int number, string description, double weight, double distance)
        {
            Number = number;
            Description = description;
            Weight = weight;
            Distance = distance;
        }
    }
}
