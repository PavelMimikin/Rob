using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan;

public class RegionUserClanData : CompositeData
{
	public IPrimitiveData<string> Id { get; }

	public IPrimitiveData<string> Name { get; }

	public IPrimitiveData<string> Tag { get; }

	public IPrimitiveData<ClanRankDescription> Rank { get; }
}
