using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench
{
	[BinarySerializable]
	public class CargoOpenWorkbenchUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> _003CAdditionalSlotDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoOpenWorkbenchSpeedupUpgradeDescription> _003CSpeedupDescriptionFunc_003Ek__BackingField;

		public bool IsAdditionalSlot
		{
			get
			{
				return false;
			}
		}

		public Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlotDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchAdditionalSlotUpgradeDescription AdditionalSlotDescription
		{
			get
			{
				return null;
			}
		}

		public Func<CargoOpenWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchSpeedupUpgradeDescription SpeedupDescription
		{
			get
			{
				return null;
			}
		}

		public CargoOpenWorkbenchUpgradeDescription(string id, int index, Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> additionalSlotDescriptionFunc, Func<CargoOpenWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc)
			: base(null, 0)
		{
		}
	}
}
