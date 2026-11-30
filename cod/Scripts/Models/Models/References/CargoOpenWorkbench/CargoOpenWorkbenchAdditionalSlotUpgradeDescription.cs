using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench
{
	[BinarySerializable]
	public class CargoOpenWorkbenchAdditionalSlotUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchAdditionalSlotUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetItem()
		{
			return null;
		}
	}
}
