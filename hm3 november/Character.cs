using System;
using System.Xml.Schema;

namespace hm3_november
{
    internal class Character
    {
        private string name;
        private int health;
        private int maxHealth;
        private int energy;
        private int maxEnergy;
        private int gold;
        private Weapon newWeapon;
        private Armor newArmor;
        private MagicRing newMagicRing;
        public string Name
        {
            get { return name; }
        }
        public int Health
        {
            get { return health; }
        }
        public int MaxHealth
        {
            get { return maxHealth; }
        }
        public int MaxEnergy
        {
            get { return maxEnergy; }
        }
        public int Gold
        {
            get { return gold; }
        }
        public Weapon NewWeapon
        {
            get { return newWeapon; }
        }
        public Armor NewArmor
        {
            get { return newArmor; }
        }
        public MagicRing NewMagicRing
        {
            get { return newMagicRing; }
        }
        public Character(string name, int health, int maxHealth, int energy, int maxEnergy, int gold)
        {
            this.name = name;
            this.health = health;
            this.maxHealth = maxHealth;
            this.energy = energy;
            this.maxEnergy = maxEnergy;
            this.gold = gold;
        }

        public void AddHealth(int value)
        {
            int sumheal = health + value;
            if (sumheal >= maxHealth)
            {
                Console.WriteLine("Максимум здоровья");
            }
            else
            {
                Console.WriteLine("Здоровье " + sumheal);
            }
        }
        public void AddEnergy(int value)
        {
            int sumenergy = energy + value;
            if (sumenergy >= maxEnergy)
            {
                Console.WriteLine("Максимум энергии");
            }
            else
            {
                Console.WriteLine("Энергия " + sumenergy);
            }
        }
        public void AddGold(int value)
        {
            if (gold + value < 0)
            {
                Console.WriteLine("Недостаточно золота!");
                return;
            }
            gold += value;
            Console.WriteLine($"Золото: {gold}");
        }
        public void EquipWeapon(Weapon weapon)
        {
            newWeapon = weapon;
            Console.WriteLine($"Экипировано оружие: {newWeapon.Name}");
        }

        public void EquipArmor(Armor armor)
        {
            newArmor = armor;
            Console.WriteLine($"Экипирована броня: {newArmor.Name}");
        }
        public void EquipRing(MagicRing ring)
        {
            newMagicRing = ring;
            Console.WriteLine($"Экипировано кольцо: {ring.Name}");
        }
        public void UnequipWeapon()
        {
            if (newWeapon != null)
            {   
                Console.WriteLine($"Снято оружие: {newWeapon.Name}");
                newWeapon = null;
            }
        }

        public void UnequipArmor()
        {
            if (newArmor != null)
            {
                Console.WriteLine($"Снята броня: {newArmor.Name}");
                newArmor = null;
            }
        }
        public void UnequipRing()
        {
            if (newMagicRing != null)
            {
                Console.WriteLine($"Снято кольцо: {newMagicRing.Name}");
                newMagicRing = null;
            }
        }
        public void ShowInfo()
        {
            Console.WriteLine("Информация о персонаже");
            Console.WriteLine("Имя " + name);
            Console.WriteLine("Текущее здоровье " + health);
            Console.WriteLine("Максимальное здоровье " + maxHealth);
            Console.WriteLine("Энергия " + energy);
            Console.WriteLine("Золото " + gold);
             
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
