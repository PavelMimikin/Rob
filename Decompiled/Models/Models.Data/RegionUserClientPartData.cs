using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Clan;
using Models.Data.Party;
using Models.References;
using Models.References.Clan;

namespace Models.Data;

public class RegionUserClientPartData : CompositeData
{
	public IPrimitiveData<long> RegionTsOffset { get; }

	public IPrimitiveData<int> CustomizationVersion { get; }

	public IPrimitiveData<bool> HasGlobalMapVehicle { get; }

	public RegionUserBattleRoomData BattleRoomData { get; }

	public BattleConnectionData BattleConnectionData { get; }

	public IPrimitiveData<bool> IsRequesting { get; }

	public RegionUserPartyData UserParty { get; }

	public PartyData Party { get; }

	public IPrimitiveData<bool> IsRequestingClan { get; }

	public ClanData Clan { get; }

	public IPrimitiveData<bool> IsClanDataActual { get; }

	public ReferenceMapData<ClanInviteSlotDescription, RegionUserClanInviteData> ClanInvites { get; }

	public IPrimitiveData<long> AvailableForJoinClansListUpdateTs { get; }

	public IPrimitiveData<bool> IsClanSearchRequest { get; }

	public IPrimitiveData<long> ClanSearchRequestTs { get; }

	public IPrimitiveData<int> ClanSearchRequestAmount { get; }

	public IPrimitiveData<long> GetConquestSectorsCooldownEndTs { get; }

	public IPrimitiveData<long> SettlementVehicleLootLifetimeEndTs { get; }

	public IPrimitiveData<bool> IsMainMenuExit { get; }

	public IPrimitiveData<long> SendMessageInChatExpiringResourceTs { get; }

	public IPrimitiveData<int> SendMessageInChatExpiringResourceAmount { get; }

	public IPrimitiveData<long> SendMessageInRealmChatExpiringResourceTs { get; }

	public IPrimitiveData<int> SendMessageInRealmChatExpiringResourceAmount { get; }

	public IPrimitiveData<long> GetClanInfoExpiringResourceTs { get; }

	public IPrimitiveData<int> GetClanInfoExpiringResourceAmount { get; }

	public IPrimitiveData<bool> IsClanBattleFound { get; }

	public IPrimitiveData<PlatformDescription> Platform { get; }

	public IPrimitiveData<long> SettlementConnectionExpiringResourceTs { get; }

	public IPrimitiveData<int> SettlementConnectionExpiringResourceAmount { get; }

	public IPrimitiveData<long> ShooterConnectionExpiringResourceTs { get; }

	public IPrimitiveData<int> ShooterConnectionExpiringResourceAmount { get; }

	public IPrimitiveData<long> RealmsListExpiringResourceTs { get; }

	public IPrimitiveData<int> RealmsListExpiringResourceAmount { get; }

	public IPrimitiveData<long> SearchRealmByIdExpiringResourceTs { get; }

	public IPrimitiveData<int> SearchRealmByIdExpiringResourceAmount { get; }

	public IPrimitiveData<bool> IsRealmInfoSubscribed { get; }

	public IPrimitiveData<bool> EOSIsRequesting { get; }

	public IPrimitiveData<long> EOSSetProductUserIdCooldownEndTs { get; }

	public ReportsData Reports { get; }

	public IPrimitiveData<long> MailboxLastChangeTs { get; }
}
