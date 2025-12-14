using InventoryLib.Inventory;
using InventoryLib.Items;
using InventoryLib.Factories;
using Xunit;

namespace InventoryLib.Tests
{
    public class InventoryTests
    {
        [Fact]
        public void AddItem_ItemIsPresentInInventory()
        {
            var inv = new Inventory();
            var sword = new Weapon { Name = "Меч", Damage = 10 };

            inv.Add(sword);

            Assert.Contains(sword, inv.Items);
            Assert.Equal(1, inv.Items.Count);
        }

        [Fact]
        public void RemoveItem_ItemRemoved()
        {
            var inv = new Inventory();
            var p = new Potion { Name = "Исцеляющее зелье", Healing = 20 };

            inv.Add(p);
            Assert.True(inv.Items.Contains(p));

            var removed = inv.Remove(p);
            Assert.True(removed);
            Assert.DoesNotContain(p, inv.Items);
        }

        [Fact]
        public void Combine_TwoWeapons_ReturnsNewWeaponWithHigherDamage()
        {
            var inv = new Inventory();
            var w1 = new Weapon { Name = "Меч", Damage = 3, Level = 1 };
            var w2 = new Weapon { Name = "Экскалибур", Damage = 5, Level = 2 };

            var combined = inv.Combine(w1, w2);

            Assert.NotNull(combined);
            Assert.IsType<Weapon>(combined);
            var cw = (Weapon)combined!;
            Assert.Equal(3 + 5 + 2, cw.Damage);
            Assert.True(cw.Level >= 2);
        }
    }
}
