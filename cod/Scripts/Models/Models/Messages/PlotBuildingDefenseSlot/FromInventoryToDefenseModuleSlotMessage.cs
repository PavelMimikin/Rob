using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class FromInventoryToDefenseModuleSlotMessage : DefenseBlockSlotInventoryMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromInventoryToDefenseModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot)
			: base(null, null, 0, null)
		{
		}

		public FromInventoryToDefenseModuleSlotMessage()
			: base(null, null, 0, null)
		{
		}
	}
}
