using Framework.Replication.Data;
using Models.Data.Chat;
using Models.Data.RealmInfo.ClanConquestObjects;
using Models.Data.RealmInfo.ClanConquestSectors;
using Models.Data.RealmInfo.OwnedSettlements;
using Models.Data.RealmInfo.Realm;
using Models.Data.RealmInfo.RealmPopulation;

namespace Models.Data.RealmInfo;

public class RealmInfoData : CompositeData
{
	public RealmPopulationData Population { get; }

	public RealmOwnedSettlementsData OwnedSettlements { get; }

	public RealmClanConquestSectorsData ClanConquestSectors { get; }

	public RealmClanConquestObjectsData ClanConquestObjects { get; }

	public RealmChatMessagesData ChatMessages { get; }

	public LastCreatedRealmData LastCreatedRealm { get; }
}
