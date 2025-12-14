using InventoryLib.Items;

namespace InventoryLib.States
{
    public class UpgradedState : IItemState
    {
        public void Handle(Item item)
        {
            if (item is Weapon w)
            {
                w.Damage += 2;
                w.Level += 1;
            }
            else if (item is Armor a)
            {
                a.Defense += 2;
            }
        }
    }
}
