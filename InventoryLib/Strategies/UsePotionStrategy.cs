using InventoryLib.Items;

namespace InventoryLib.Strategies
{
    public class UsePotionStrategy : IItemUseStrategy
    {
        public void Use(Inventory.Inventory inventory, Item item)
        {
            if (item is not Potion potion) return;

            inventory.Remove(item);
            Console.WriteLine($"{potion.Name} использовано, восстановлено {potion.Healing} HP");
        }
    }
}
