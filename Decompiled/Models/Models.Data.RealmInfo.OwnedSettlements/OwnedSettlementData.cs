using Framework.Replication.Data;
using Models.Data.Clan;
using Models.Data.Settlement;

namespace Models.Data.RealmInfo.OwnedSettlements;

public class OwnedSettlementData : CompositeData
{
	public NicknameData OwnerName { get; }

	public SettlementNameData SettlementName { get; }

	public ClanTagData ClanTagData { get; }
}
