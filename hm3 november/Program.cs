using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime;

namespace hm3_november
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите имя персонажа");
            var name = Console.ReadLine();
            Console.WriteLine("Введите текущее и максимальное здоровья");
            int health = IntInput();
            int maxhealth = IntInput();
            Console.WriteLine("Введите текущее и максимальное количество энергии");
            int energy = IntInput();
            int maxenergy = IntInput();
            Console.WriteLine("Введите количество золота");
            int gold = IntInput();

            Character character = new Character(name, health, maxhealth, energy, maxenergy, gold);
            Console.WriteLine("Введите максимальное количество элементов");
            int num = IntInput();
            Inventory inventory = new Inventory(num);

            List<Item> items = new List<Item>(num);
            ListAdd(items);
            Console.WriteLine("");
            InventoryAdd(inventory, items, num);
            while (true)
            {
                Console.WriteLine("");
                character.ShowInfo();
                Console.WriteLine("");
                inventory.ShowInventory();
                Console.WriteLine("");
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Использовать предмет");
                Console.WriteLine("2 - Экипировать предмет");
                Console.WriteLine("3 - Продать предмет");
                Console.WriteLine("4 - Выбросить предмет");
                Console.WriteLine("0 - Выход");

                Console.WriteLine("Введите номер действия");
                int b = IntInput();

                if (b == 0)
                {
                    Console.WriteLine("Программа завершена. Выход");
                    break;
                }

                Console.Write("Введите индекс предмета: ");
                int index = IntInput();
                Item item = inventory.GetItem(index);
                if (item == null) continue;

                switch (b)
                {
                    case 1:
                        if (item is IUsable usable)
                        {
                            usable.Use(character);
                            inventory.RemoveAt(index);
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя использовать");
                        }
                        break;
                    case 2:
                        if (item is IEquipable equipable)
                        {
                            equipable.Equip(character);
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя экипировать");
                        }
                        break;
                    case 3:
                        if (item is ISellable sellable)
                        {
                            sellable.Sell(character);
                            inventory.RemoveAt(index);
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя продать");
                        }
                        break;
                    case 4:
                        if (item is IDiscardable discardable)
                        {
                            discardable.Discard();
                            inventory.RemoveAt(index);
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя выбросить");
                        }
                        break;
                    default:
                        Console.WriteLine("Ошибка ввода");
                        break;
                }
                Console.ReadKey();
                Console.Clear();

            }
            Console.WriteLine("Завершено");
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
        static public void ListAdd(List<Item> list)
        {
            list.Add(new Gem("Драгоценный камень", "продается"));
            list.Add(new HealthPotion("Зелье здоровья", "Восстанавливает здоровье"));
            list.Add(new OldBoot("Старый ботинок", "бесполезная вещь"));
            list.Add(new Food("Еда", "восстанавливает энергию"));
            list.Add(new Armor("Броня", "защищает"));
            list.Add(new Weapon("Оружие", "стреляет"));
            list.Add(new MagicRing("Магическое кольцо", "повышает характеристики", 50));
            Console.WriteLine("Список предметов");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i+1} - {list[i].Name}");
            }
        }
        static public void InventoryAdd(Inventory inventory, List<Item> items, int num)
        {
            int a = 0;
            while (a <= num)
            {
                Console.WriteLine("Введите номер предмета, который хотите добвить");
                int number = IntInput();

                switch (number)
                {
                    case 1:
                        inventory.Add(items[0]);
                        a++;
                        break;
                    case 2:
                        inventory.Add(items[1]);
                        a++;
                        break;
                    case 3:
                        inventory.Add(items[2]);
                        a++;
                        break;
                    case 4:
                        inventory.Add(items[3]);
                        a++;
                        break;
                    case 5:
                        inventory.Add(items[4]);
                        a++;
                        break;
                    case 6:
                        inventory.Add(items[5]);
                        a++;
                        break;
                    case 7:
                        inventory.Add(items[6]);
                        break;
                    default:
                        Console.WriteLine("Ошибка");
                        break;
                }

            }
        }
    }
}
