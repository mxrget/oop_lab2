using InventoryLib.Items;
using System.Collections.ObjectModel;

namespace InventoryLib.Inventory
{
    public class Inventory
    {
        private readonly List<Item> _items = new();

        public IReadOnlyList<Item> Items => new ReadOnlyCollection<Item>(_items);

        public void Add(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        public bool Remove(Item item) => _items.Remove(item);

        public void UseItem(Item item)
        {
            if (!_items.Contains(item)) throw new InvalidOperationException("Item not found in inventory");
            item.Use(this);
        }

        public void Equip(Item item)
        {
            if (!_items.Contains(item)) throw new InvalidOperationException("Item not found in inventory");

            if (item is Items.Weapon)
            {
                foreach (var it in _items.OfType<Weapon>()) it.IsEquipped = false;
            }

            item.IsEquipped = true;
        }

        public Item? Combine(Item a, Item b)
        {
            if (a is Weapon wa && b is Weapon wb)
            {
                var builder = new Builders.WeaponBuilder()
                    .SetName($"{wa.Name}-{wb.Name} Сплав")
                    .SetDamage(wa.Damage + wb.Damage + 2)
                    .SetLevel(Math.Max(wa.Level, wb.Level) + 1);

                var newWeapon = builder.Build();
                return newWeapon;
            }

            if (a is Potion pa && b is Potion pb)
            {
                var newPotion = new Potion { Name = $"{pa.Name}+{pb.Name}", Healing = pa.Healing + pb.Healing };
                return newPotion;
            }

            return null;
        }
    }
}
