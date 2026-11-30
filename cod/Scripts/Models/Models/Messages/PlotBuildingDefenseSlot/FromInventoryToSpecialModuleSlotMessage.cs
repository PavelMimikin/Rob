using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class FromInventoryToSpecialModuleSlotMessage : DefenseBlockSlotInventoryMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromInventoryToSpecialModuleSlotMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot)
			: base(null, null, 0, null)
		{
		}

		public FromInventoryToSpecialModuleSlotMessage()
			: base(null, null, 0, null)
		{
		}
	}
}
