using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench
{
	[BinarySerializable]
	public class CargoChargeWorkbenchSpeedupUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> _003CSlotTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSpeedupPercent_003Ek__BackingField;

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

		public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> SlotTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotTypeFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription SlotType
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

		public CargoChargeWorkbenchSpeedupUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> slotTypeFunc, float speedupPercent)
			: base(null, 0)
		{
		}
	}
}
