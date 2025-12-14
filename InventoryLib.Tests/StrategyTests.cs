using InventoryLib.Inventory;
using InventoryLib.Items;
using Xunit;

namespace InventoryLib.Tests
{
    public class StrategyTests
    {
        [Fact]
        public void UsePotion_RemovesPotionFromInventory()
        {
            var inv = new Inventory();
            var potion = new Potion { Name = "Большое исцеляющее зелье", Healing = 50 };

            inv.Add(potion);
            Assert.Contains(potion, inv.Items);

            inv.UseItem(potion);

            Assert.DoesNotContain(potion, inv.Items);
        }

        [Fact]
        public void UseWeapon_EquipsWeapon()
        {
            var inv = new Inventory();
            var w1 = new Weapon { Name = "Топор", Damage = 7 };
            var w2 = new Weapon { Name = "Кинжал", Damage = 3 };

            inv.Add(w1);
            inv.Add(w2);
            inv.UseItem(w2);

            Assert.True(w2.IsEquipped);
            Assert.False(w1.IsEquipped);
        }
    }
}
