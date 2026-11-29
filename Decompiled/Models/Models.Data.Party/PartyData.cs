using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Chat;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;

namespace Models.Data.Party;

public class PartyData : CompositeData
{
	public ReferenceMapData<PartyInviteSlotDescription, PartyInviteData> Invites { get; }

	public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> Members { get; }

	public IPrimitiveData<bool> IsReadyCheck { get; }

	public IPrimitiveData<PartyMemberSlotDescription> ReadyCheckInitiator { get; }

	public IPrimitiveData<long> ReadyCheckEndTs { get; }

	public ReferenceData<BattleModeDescription> PartyEnterBattleMode { get; }

	public ReferenceData<LocationDescription> PartyEnterLocation { get; }

	public ReferenceData<SectorDescription> PartyEnterSector { get; }

	public ReferenceData<SettlementDescription> PartyEnterSettlement { get; }

	public ChatMessagesData Chat { get; }
}
