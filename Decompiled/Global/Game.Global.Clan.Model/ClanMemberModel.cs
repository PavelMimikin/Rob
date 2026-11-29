using Framework.Replication.Data.Primitive;
using Models.Data.Clan;
using Models.References;
using Models.References.Clan;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Global.Clan.Model;

public class ClanMemberModel
{
	private readonly ClanMemberData _data;

	private readonly IPrimitiveData<ClanMemberSlotDescription> _dataLeaderSlot;

	public ClanMemberSlotDescription Slot { get; }

	public bool IsExist => false;

	public long PublicId => 0L;

	public string Name => null;

	public ClanRankDescription Rank => null;

	public bool IsLeader => false;

	public bool IsOnline => false;

	public long LastOnlineTs => 0L;

	public LocationDescription Location => null;

	public SettlementDescription Settlement => null;

	public SectorDescription Sector => null;

	public bool IsClanBattle => false;

	public ClanMemberModel(ClanMemberSlotDescription slot, ClanMemberData data, IPrimitiveData<ClanMemberSlotDescription> dataLeaderSlot)
	{
	}
}
