using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CryptoFarm;

namespace Models.Data.Settlement.CryptoWorkbench;

public class CryptoWorkbenchDatabaseData : CompositeData
{
	public IPrimitiveData<CryptoWorkbenchDescription> Description { get; }

	public IPrimitiveData<int> OutputCountData { get; }

	public ReferenceMapData<CryptoWorkbenchVideoCardSlotDescription, CryptoWorkbenchVideoCardData> VideoCardsData { get; }

	public ReferenceMapData<CryptoWorkbenchEfficiencyUpgradeSlotDescription, IPrimitiveData<CryptoWorkbenchEfficiencyUpgradeDescription>> EfficiencyUpgrades { get; }

	public ReferenceMapData<CryptoWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CryptoWorkbenchSpeedupUpgradeDescription>> SpeedupUpgrades { get; }

	public IPrimitiveData<long> LastUpdateTs { get; }

	public CryptoWorkbenchDatabaseData()
	{
	}

	public CryptoWorkbenchDatabaseData(CryptoWorkbenchDatabaseData data)
	{
	}
}
