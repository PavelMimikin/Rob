using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoInventory
{
	[BinarySerializable]
	public class CargoInventorySlotDescription : MyEnumItem
	{
		private static readonly List<CargoInventorySlotDescription> _slots;

		public static CargoInventorySlotDescription Get(int index)
		{
			return null;
		}

		public CargoInventorySlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
