using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.MoneyWorkbench;

namespace Models.Data.Settlement.MoneyWorkbench;

public class MoneyWorkbenchUpgradesData : CompositeData
{
	public ReferenceMapData<MoneyWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<MoneyWorkbenchSpeedupUpgradeDescription>> SpeedupSlots { get; }
}
