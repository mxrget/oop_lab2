namespace InventoryLib.Items
{
    public class QuestItem : Item
    {
        public string Description { get; set; } = string.Empty;

        public QuestItem()
        {
            UseStrategy = null;
        }
    }
}
