using System;

namespace hm3_november
{
    internal abstract class Item
    {
        private string name;
        private string description;

        public Item(string name, string description)
        {
            this.name = name;
            this.description = description;
        }
        public string Name
        {
            get { return name; }
        }
        public string Description
        {
            get { return description; }
        }


        public virtual void ShowInfo()
        {
            Console.WriteLine("Имя предмета " + name +";Описание " + description);
        }
    }
}
