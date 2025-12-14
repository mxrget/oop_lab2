using InventoryLib.Items;

namespace InventoryLib.Factories
{
    public interface IItemFactory
    {
        Weapon CreateWeapon(string name, int damage, int level = 1);
        Armor CreateArmor(string name, int defense);
        Potion CreatePotion(string name, int healing);
        QuestItem CreateQuestItem(string name, string description);
    }
}
