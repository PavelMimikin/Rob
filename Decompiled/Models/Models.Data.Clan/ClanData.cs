using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Chat;
using Models.Data.Options;
using Models.Models.Realm;
using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.Realm;
using Models.Utils.Data.Option;

namespace Models.Data.Clan;

public class ClanData : OptionCompositeData<RoomDataOption>
{
	public MigrationVersionData MigrationVersion { get; }

	public IPrimitiveData<string> Name { get; }

	public IPrimitiveData<string> Tag { get; }

	public IPrimitiveData<int> RealmId { get; }

	public IPrimitiveData<long> RealmStartTs { get; }

	public IPrimitiveData<RealmVersion> RealmVersion { get; }

	public ReferenceMapData<ClanMemberSlotDescription, ClanMemberData> Members { get; }

	public IPrimitiveData<ClanMemberSlotDescription> LeaderSlot { get; }

	public IPrimitiveData<ClanEnterTypeDescription> EnterType { get; }

	public IPrimitiveData<ClanLanguageDescription> Language { get; }

	public IPrimitiveData<ClanEmblemDescription> Emblem { get; }

	public IPrimitiveData<string> Description { get; }

	public IPrimitiveData<bool> IsRemoving { get; }

	public DictionaryData<int, ClanRequestData> Requests { get; }

	public DictionaryData<int, PrivateIdData> RequestOwners { get; }

	public IPrimitiveData<string> Announcement { get; }

	public DictionaryData<int, IPrimitiveData<string>> JoinConfirmations { get; }

	public DictionaryData<int, IPrimitiveData<string>> LeaveConfirmations { get; }

	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleBetData> ObjectsClanBattleBets { get; }

	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleAppointmentData> ObjectsClanBattleAppointments { get; }

	public DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData<int>> OwnedClanConquestObjects { get; }

	public IPrimitiveData<int> Coins { get; }

	public ReferenceMapData<ClanLogSlotDescription, ByteArrayData> Logs { get; }

	public IPrimitiveData<ClanLogSlotDescription> LastLogsSlot { get; }

	public ClanBattleBetProcessData ClanBattleBetProcess { get; }

	public IPrimitiveData<ClanConquestObjectTypeDescription> ChangeStartOffsetIndexObject { get; }

	public IPrimitiveData<SectorDescription> ChangeStartOffsetIndexSector { get; }

	public IPrimitiveData<int> ChangeStartOffsetIndex { get; }

	public IPrimitiveData<long> ClanBattleBetExpiringResourceTs { get; }

	public IPrimitiveData<int> ClanBattleBetExpiringResourceAmount { get; }

	public IPrimitiveData<long> ChangeStartOffsetIndexExpiringResourceTs { get; }

	public IPrimitiveData<int> ChangeStartOffsetIndexExpiringResourceAmount { get; }

	public ReferenceMapData<SectorDescription, ClanBattleBetData> SectorsClanBattleBets { get; }

	public ReferenceMapData<SectorDescription, ClanBattleAppointmentData> SectorsClanBattleAppointments { get; }

	public DictionaryData<SectorDescription, OwnedClanConquestSectorData> OwnedClanConquestSectors { get; }

	public IPrimitiveData<long> ChangeEmblemCooldownEndTs { get; }

	public IPrimitiveData<bool> IsChangingEmblem { get; }

	public IPrimitiveData<long> ConquestItemsTakeRewardsCooldownStartTs { get; }

	public ChatMessagesData Chat { get; }

	public ClanData()
	{
	}

	public ClanData(ClanData data, RoomDataOption option)
	{
	}
}
