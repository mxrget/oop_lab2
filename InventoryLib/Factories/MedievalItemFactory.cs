using InventoryLib.Items;

namespace InventoryLib.Factories
{
    public class MedievalItemFactory : IItemFactory
    {
        public Weapon CreateWeapon(string name, int damage, int level = 1)
            => new Weapon { Name = name, Damage = damage, Level = level };

        public Armor CreateArmor(string name, int defense)
            => new Armor { Name = name, Defense = defense };

        public Potion CreatePotion(string name, int healing)
            => new Potion { Name = name, Healing = healing };

        public QuestItem CreateQuestItem(string name, string description)
            => new QuestItem { Name = name, Description = description };
    }
}
