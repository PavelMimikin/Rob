using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoOpenWorkbench;

namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchUpgradesData : CompositeData
{
	public ReferenceMapData<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalCargoSlots { get; }

	public ReferenceMapData<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoOpenWorkbenchSpeedupUpgradeDescription>> SpeedupSlots { get; }
}
