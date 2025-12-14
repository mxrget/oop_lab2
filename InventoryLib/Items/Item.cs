namespace InventoryLib.Items
{
    public abstract class Item
    {
        public string Name { get; set; } = string.Empty;
        public double Weight { get; set; } = 0;

        public States.IItemState State { get; set; } = new States.NormalState();

        public Strategies.IItemUseStrategy? UseStrategy { get; set; }

        public bool IsEquipped { get; set; } = false;

        public virtual void Use(Inventory.Inventory inventory)
        {
            UseStrategy?.Use(inventory, this);
        }

        public virtual void ApplyState() => State.Handle(this);
    }
}
