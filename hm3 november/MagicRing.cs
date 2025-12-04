using System;

namespace hm3_november
{
    internal class MagicRing : Item, IEquipable, ISellable
    {
        public int Price { get; }

        public MagicRing(string name, string description, int price) : base(name, description)
        {
            this.Price = price;
        }

        public void Equip(Character user)
        {
            Console.WriteLine($"{Name} экипировано. Магическая аура окружает вас.");
        }

        public void Sell(Character user)
        {

            Console.WriteLine("введите цену");
            int price = IntInput();
            user.AddGold(Price);
            Console.WriteLine($"Продан {Name} за {Price} золота.");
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
