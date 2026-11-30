using System.Collections.Generic;
using Models.Messages.Inventory.Take;
using Models.References;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class InventoryTakeExtensions
	{
		public static InventoryTakeMessage SingleCommandMessage(int entityId, InventoryTakeCommandTypeDescription type, InventorySlotDescription fromSlot, int toSlotIndex, int count)
		{
			return null;
		}

		public static InventoryTakeMessage SinglePageMessage(int entityId, List<InventoryTakeCommand> commands)
		{
			return null;
		}
	}
}
