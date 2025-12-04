using System;
using System.Collections.Generic;

namespace hm3_november
{
    internal class Inventory
    {
        private List<Item> items = new List<Item>();
        private int maxCount;

        public int MaxCount
        {
            get { return maxCount; }
        }

        public Inventory(int maxCount)
        {
            this.maxCount = maxCount;
        }
        public bool Add(Item item)
        {
            if (item is IStackable stackableItem)
            {
                var existingItem = items.Find(i => i.Name == item.Name && i is IStackable);
                if (existingItem != null && existingItem is IStackable existingStackable)
                {
                    existingStackable.AddOne();
                    return true;
                }
            }
            if (items.Count >= maxCount)
            {
                Console.WriteLine("Инвентарь полон!");
                return false;
            }

            items.Add(item);
            return true;
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Неверный индекс!");
                return;
            }

            var item = items[index];
            if (item is IStackable stackable)
            {
                stackable.RemoveOne();
                if (stackable.Count <= 0)
                {
                    items.RemoveAt(index);
                }
            }
            else
            {
                items.RemoveAt(index);
            }
        }

        public Item GetItem(int index) 
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Неверный индекс!");
                return null;
            }
            return items[index];
        }
        public void ShowInventory()
        {
            Console.WriteLine("Инвентарь");
            if (items.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст");
                return;
            }

            for (int i = 0; i < items.Count; i++) 
            {
                var item = items[i];
                if (item is IStackable stackable)
                {
                    Console.WriteLine($"[{i+1}] {item.Name} x{stackable.Count} - {item.Description}; индекс - {i}");
                }
                else
                {
                    Console.WriteLine($"[{i + 1}] {item.Name} - {item.Description}; индекс - {i}");
                }
            }
        }
    }
}
