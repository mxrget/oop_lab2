using InventoryLib.Items;

namespace InventoryLib.Strategies
{
    public class EquipWeaponStrategy : IItemUseStrategy
    {
        public void Use(Inventory.Inventory inventory, Item item)
        {
            if (item is Weapon)
            {
                inventory.Equip(item);
                Console.WriteLine($"{item.Name} экипирован(а).");
            }
        }
    }
}
