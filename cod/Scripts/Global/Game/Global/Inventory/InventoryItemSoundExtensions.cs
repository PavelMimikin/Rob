using AK.Wwise;
using Models.References.Inventory;

namespace Game.Global.Inventory
{
	public static class InventoryItemSoundExtensions
	{
		public static Event GetDragEvent(this InventoryItemDescription itemDescription, InventoryItemViewDescriptions viewDescriptions, InventoryItemTypeViewDescriptions typeViewDescriptions)
		{
			return null;
		}

		public static Event GetDropEvent(this InventoryItemDescription itemDescription, InventoryItemViewDescriptions viewDescriptions, InventoryItemTypeViewDescriptions typeViewDescriptions)
		{
			return null;
		}

		private static Event GetEvent(Event itemEvent, Event typeEvent)
		{
			return null;
		}
	}
}
