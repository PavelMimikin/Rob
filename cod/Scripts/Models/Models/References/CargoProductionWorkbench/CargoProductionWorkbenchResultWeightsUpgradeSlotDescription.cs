using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoProductionWorkbench
{
	[BinarySerializable]
	public class CargoProductionWorkbenchResultWeightsUpgradeSlotDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> _003CTypeFunc_003Ek__BackingField;

		public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public CargoProductionWorkbenchResultWeightsUpgradeSlotDescription(string id, int index, Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> typeFunc)
			: base(null, 0)
		{
		}
	}
}
