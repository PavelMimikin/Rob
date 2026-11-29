using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.MoneyWorkbench;

public class MoneyWorkbenchData : CompositeData
{
	public IPrimitiveData<int> DirtyAmount { get; }

	public IPrimitiveData<int> CleanAmount { get; }

	public IPrimitiveData<long> LastTickTs { get; }

	public IPrimitiveData<bool> IsLaunderingActive { get; }

	public MoneyWorkbenchUpgradesData Upgrades { get; }

	public ListData<PublicIdData> PoopPilePlacers { get; }
}
