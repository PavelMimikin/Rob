using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class InventorySlotDescription : MyEnumItem
	{
		private static readonly List<InventorySlotDescription> _slots;

		public static InventorySlotDescription Get(int index)
		{
			return null;
		}

		public InventorySlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
