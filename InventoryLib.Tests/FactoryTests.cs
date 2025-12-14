using InventoryLib.Factories;
using Xunit;

namespace InventoryLib.Tests
{
    public class FactoryTests
    {
        [Fact]
        public void MedievalFactory_CreatesItems()
        {
            IItemFactory factory = new MedievalItemFactory();

            var sword = factory.CreateWeapon("Меч рыцаря", 12, level: 1);
            var armor = factory.CreateArmor("Кольчуга", 8);
            var potion = factory.CreatePotion("Малое исцеляющее зелье", 15);
            var quest = factory.CreateQuestItem("Печать", "Королевская печать");

            Assert.Equal("Меч рыцаря", sword.Name);
            Assert.Equal(12, sword.Damage);
            Assert.Equal(8, armor.Defense);
            Assert.Equal(15, potion.Healing);
            Assert.Equal("Печать", quest.Name);
        }
    }
}
