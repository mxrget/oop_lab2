using InventoryLib.Strategies;

namespace InventoryLib.Items
{
    public class Potion : Item
    {
        public int Healing { get; set; }

        public Potion()
        {
            UseStrategy = new UsePotionStrategy();
        }
    }
}
