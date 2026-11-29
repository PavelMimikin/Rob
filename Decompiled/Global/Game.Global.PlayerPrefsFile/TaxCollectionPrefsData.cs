using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.References;
using Models.References.Realm;

namespace Game.Global.PlayerPrefsFile;

public class TaxCollectionPrefsData : CompositeData
{
	public ReferenceMapData<SectorDescription, ReferenceMapData<SettlementDescription, TimestampData>> TaxSettlementCooldownEndTs { get; }

	public TimestampData TaxClanCooldownEndTs { get; }
}
