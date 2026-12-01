namespace Delivery
{
    // ТРАНСПОРТ (абстрактний: самого "просто транспорту" не буває)
    abstract class Transport
    {
        public string Name;
        public double MaxWeight;
        public bool IsBusy; // true - зайнятий, false - вільний

        // Абстрактний метод: тут формули немає, її напише кожен вид транспорту
        public abstract double CalculateCost(Order order);

        // Віртуальний метод: перевіряє тільки вагу.
        // Його можна перевизначити в дочірньому класі
        public virtual bool CanTake(Order order)
        {
            if (order.Weight <= MaxWeight)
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
