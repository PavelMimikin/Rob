using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoProductionWorkbench
{
	[BinarySerializable]
	public class CargoProductionWorkbenchResultWeightsUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> _003CSlotTypeFunc_003Ek__BackingField;

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Item
		{
			get
			{
				return null;
			}
		}

		public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> SlotTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotTypeFunc_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription SlotType
		{
			get
			{
				return null;
			}
		}

		public CargoProductionWorkbenchResultWeightsUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> slotTypeFunc)
			: base(null, 0)
		{
		}
	}
}
