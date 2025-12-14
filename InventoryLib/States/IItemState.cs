using InventoryLib.Items;

namespace InventoryLib.States
{
    public interface IItemState
    {
        void Handle(Item item);
    }
}
