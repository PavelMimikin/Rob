using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class SwapInventoryWithDefenseModuleSlotMessage : DefenseBlockSlotInventoryMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SwapInventoryWithDefenseModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot)
			: base(null, null, 0, null)
		{
		}

		public SwapInventoryWithDefenseModuleSlotMessage()
			: base(null, null, 0, null)
		{
		}
	}
}
