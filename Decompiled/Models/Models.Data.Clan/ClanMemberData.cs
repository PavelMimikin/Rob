using Framework.Replication.Data.Primitive;
using Models.Data.Options;
using Models.References;
using Models.References.Clan;
using Models.References.Location;
using Models.References.Realm;
using Models.Utils.Data.Option;

namespace Models.Data.Clan;

public class ClanMemberData : OptionCompositeData<RoomDataOption>
{
	public IPrimitiveData<string> PrivateId { get; }

	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> Name { get; }

	public IPrimitiveData<ClanRankDescription> Rank { get; }

	public IPrimitiveData<long> LastOnlineTs { get; }

	public IPrimitiveData<bool> IsOnline { get; }

	public IPrimitiveData<BattleModeDescription> BattleMode { get; }

	public IPrimitiveData<LocationDescription> Location { get; }

	public IPrimitiveData<SectorDescription> Sector { get; }

	public IPrimitiveData<SettlementDescription> Settlement { get; }

	public IPrimitiveData<int> TransactionCoinsNumber { get; }

	public ClanMemberData()
	{
	}

	public ClanMemberData(ClanMemberData data, RoomDataOption option)
	{
	}
}
