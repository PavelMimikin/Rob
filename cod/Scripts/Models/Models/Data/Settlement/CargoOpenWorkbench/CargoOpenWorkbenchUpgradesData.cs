using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoOpenWorkbench;

namespace Models.Data.Settlement.CargoOpenWorkbench
{
	public class CargoOpenWorkbenchUpgradesData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> _003CAdditionalCargoSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoOpenWorkbenchSpeedupUpgradeDescription>> _003CSpeedupSlots_003Ek__BackingField;

		public ReferenceMapData<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalCargoSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalCargoSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoOpenWorkbenchSpeedupUpgradeDescription>> SpeedupSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupSlots_003Ek__BackingField;
			}
		}
	}
}
