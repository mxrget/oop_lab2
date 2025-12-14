using InventoryLib.Items;

namespace InventoryLib.Builders
{
    public class WeaponBuilder
    {
        private readonly Weapon _weapon = new();

        public WeaponBuilder SetName(string name) { _weapon.Name = name; return this; }
        public WeaponBuilder SetDamage(int damage) { _weapon.Damage = damage; return this; }
        public WeaponBuilder SetLevel(int level) { _weapon.Level = level; return this; }
        public WeaponBuilder SetWeight(double weight) { _weapon.Weight = weight; return this; }

        public Weapon Build() => _weapon;
    }
}
