using System;

namespace hm3_november
{
    internal class Food : Item, IUsable, IStackable
    {
        private int energypoint;
        private int count = 1;
        public int Count { get { return count; } }
        public int Energypoint
        {
            get { return energypoint; }
        }
        public void AddOne()
        {
            count++;
        }
        public void RemoveOne()
        {
            count--;
        }
        public Food(string name, string description) : base(name, description)
        {
        }
        public void Use(Character user)
        {
            Console.WriteLine("Введите количество энергии");
            int energypoint = IntInput();
            user.AddEnergy(energypoint);
            Console.WriteLine(user.Name + " поел и восстановил энергию");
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
