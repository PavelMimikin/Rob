using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench
{
	[BinarySerializable]
	public class CargoOpenWorkbenchSpeedupUpgradeSlotDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> _003CTypeFunc_003Ek__BackingField;

		public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public CargoOpenWorkbenchSpeedupUpgradeSlotDescription(string id, int index, Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> typeFunc)
			: base(null, 0)
		{
		}
	}
}
