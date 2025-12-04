using System;

namespace hm3_november
{
    internal class Gem : Item, ISellable, IStackable
    {
        private int price;
        private int count = 1;
        public int Count { get { return count; } }
        public void AddOne()
        {
            count++;
        }
        public void RemoveOne()
        {
            count--;
        }
        public int Price
        {
            get { return price; }
        }
        public Gem(string name, string description) : base(name, description)
        {
        }
        public void Sell(Character user)
        {
            Console.WriteLine("введите цену");
            int price = IntInput();
            user.AddGold(price);
            Console.WriteLine($"Продан {Name} за {price} золота.");
        }
        static public int IntInput()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    return number;
                }
                else
                {
                    Console.WriteLine("error");
                }
            }
        }
    }
}
