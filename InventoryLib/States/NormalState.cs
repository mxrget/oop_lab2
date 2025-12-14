using InventoryLib.Items;

namespace InventoryLib.States
{
    public class NormalState : IItemState
    {
        public void Handle(Item item)
        {
            // нормальное состояние => никаких дополнительных действий
        }
    }
}
