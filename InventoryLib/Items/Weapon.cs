using InventoryLib.States;
using InventoryLib.Strategies;

namespace InventoryLib.Items
{
    public class Weapon : Item
    {
        public int Damage { get; set; }
        public int Level { get; set; } = 1;

        public Weapon()
        {
            UseStrategy = new EquipWeaponStrategy();
            State = new NormalState();
        }
        
        public void Upgrade()
        {
            State = new UpgradedState();
            ApplyState();
        }
    }
}
