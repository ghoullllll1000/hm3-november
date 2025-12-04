using System;
using System.Xml.Linq;

namespace hm3_november
{
    internal class HealthPotion : Item,IUsable, IStackable
    {
        private int healpoint;
        private int count = 1;

        public int Count
        {
            get { return count; }
        }
        public int Healpoint
        {
            get { return healpoint; }
        }
        public HealthPotion(string name, string description) : base(name, description)
        {
        }
        public void AddOne()
        {
            count++;
        }
        public void RemoveOne()
        {
            count--;
        }
        public void Use(Character user)
        {
            int healpotion = IntInput();
            user.AddHealth(healpoint);
            Console.WriteLine(user.Name + " использовал " + Name );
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
