using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class SwapInventoryWithSpecialModuleSlotMessage : DefenseBlockSlotInventoryMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SwapInventoryWithSpecialModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot)
			: base(null, null, 0, null)
		{
		}

		public SwapInventoryWithSpecialModuleSlotMessage()
			: base(null, null, 0, null)
		{
		}
	}
}
