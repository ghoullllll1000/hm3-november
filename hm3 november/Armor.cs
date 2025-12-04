namespace hm3_november
{
    internal class Armor : Item, IEquipable
    {
        public Armor(string name, string descertiption): base(name, descertiption)
        {
            name = "Броня";
        }
        public void Equip(Character user)
        {
            user.EquipArmor(this);
        }
    }
}
