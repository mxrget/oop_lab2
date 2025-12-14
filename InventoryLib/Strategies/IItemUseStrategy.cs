using InventoryLib.Items;

namespace InventoryLib.Strategies
{
    public interface IItemUseStrategy
    {
        void Use(Inventory.Inventory inventory, Item item);
    }
}
