using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class FromSpecialModuleSlotToInventoryMessage : DefenseBlockSlotInventoryMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromSpecialModuleSlotToInventoryMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot)
			: base(null, null, 0, null)
		{
		}

		public FromSpecialModuleSlotToInventoryMessage()
			: base(null, null, 0, null)
		{
		}
	}
}
