using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench
{
	[BinarySerializable]
	public class CargoChargeWorkbenchSpeedupUpgradeSlotDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> _003CTypeFunc_003Ek__BackingField;

		public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchSpeedupUpgradeSlotDescription(string id, int index, Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> typeFunc)
			: base(null, 0)
		{
		}
	}
}
