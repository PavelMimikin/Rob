using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.Messages.PlotBuildingDefenseSlot
{
	public class FromDefenseModuleSlotToInventoryMessage : DefenseBlockSlotInventoryMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FromDefenseModuleSlotToInventoryMessage(InventorySlotDescription inventorySlot, int entityId, DefenseBlockModuleSlotDescription defenseBlockSlot)
			: base(null, null, 0, null)
		{
		}

		public FromDefenseModuleSlotToInventoryMessage()
			: base(null, null, 0, null)
		{
		}
	}
}
