using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoChargeWorkbench;

namespace Models.Data.Settlement.CargoChargeWorkbench;

public class CargoChargeWorkbenchUpgradesData : CompositeData
{
	public ReferenceMapData<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoChargeWorkbenchSpeedupUpgradeDescription>> Speedup { get; }
}
