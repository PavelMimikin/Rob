using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench
{
	[BinarySerializable]
	public class CargoOpenWorkbenchSpeedupUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CSpeedupPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> _003CSlotTypeFunc_003Ek__BackingField;

		public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription SlotType
		{
			get
			{
				return null;
			}
		}

		public float SpeedupPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupPercent_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> SlotTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotTypeFunc_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> slotTypeFunc, float speedupPercent)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetItem()
		{
			return null;
		}
	}
}
