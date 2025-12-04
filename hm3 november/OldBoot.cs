using System;

namespace hm3_november
{
    internal class OldBoot : Item, IDiscardable
    {
        public OldBoot(string name, string description) : base(name, description)
        {
            name = "Старый ботинок";
        }
        public void Discard()
        {
            Console.WriteLine(Name + " выкинут");
        }
    }
}
