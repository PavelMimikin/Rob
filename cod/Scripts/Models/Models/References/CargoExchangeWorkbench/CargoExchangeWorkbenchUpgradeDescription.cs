using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench
{
	[BinarySerializable]
	public class CargoExchangeWorkbenchUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> _003CSpeedupDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> _003CAdditionalSlotFunc_003Ek__BackingField;

		public Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchSpeedupUpgradeDescription SpeedupDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlotFunc_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchAdditionalSlotUpgradeDescription AdditionalSlot
		{
			get
			{
				return null;
			}
		}

		public CargoExchangeWorkbenchUpgradeDescription(string id, int index, Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc, Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> additionalSlotFunc)
			: base(null, 0)
		{
		}
	}
}
