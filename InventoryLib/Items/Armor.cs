using InventoryLib.States;

namespace InventoryLib.Items
{
    public class Armor : Item
    {
        public int Defense { get; set; }

        public Armor()
        {
            State = new NormalState();
        }

        public void Upgrade()
        {
            State = new UpgradedState();
            ApplyState();
        }
    }
}
