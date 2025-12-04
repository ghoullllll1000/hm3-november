using System.Globalization;

namespace hm3_november
{
    internal class Weapon : Item, IEquipable
    {
        public Weapon(string name, string descertiption) : base(name, descertiption)
        {
            name = "Оружие";
        }
        public void Equip(Character user)
        {
            user.EquipWeapon(this);
        }
    }
}
