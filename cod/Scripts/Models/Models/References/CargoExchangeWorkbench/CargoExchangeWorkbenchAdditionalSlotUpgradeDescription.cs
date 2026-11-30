using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench
{
	[BinarySerializable]
	public class CargoExchangeWorkbenchAdditionalSlotUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAdditionalSlots_003Ek__BackingField;

		public Func<InventoryItemDescription> InventoryItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription InventoryItem
		{
			get
			{
				return null;
			}
		}

		public int AdditionalSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlots_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchAdditionalSlotUpgradeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, int additionalSlots)
			: base(null, 0)
		{
		}
	}
}
