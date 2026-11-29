using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoProductionWorkbench;

namespace Models.Data.Settlement.CargoProductionWorkbench;

public class CargoProductionWorkbenchUpgradesData : CompositeData
{
	public ReferenceMapData<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveData<CargoProductionWorkbenchResultWeightsUpgradeDescription>> ResultWeights { get; }
}
