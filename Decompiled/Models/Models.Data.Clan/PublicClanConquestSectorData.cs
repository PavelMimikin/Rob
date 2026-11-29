using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan;

public class PublicClanConquestSectorData : CompositeData
{
	public IPrimitiveData<string> ClanId { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<string> ClanName { get; }

	public IPrimitiveData<ClanEmblemDescription> Emblem { get; }

	public IPrimitiveData<int> ClanBattleStartOffsetIndex { get; }

	public PublicClanConquestSectorData()
	{
	}

	public PublicClanConquestSectorData(ClanConquestSectorData data)
	{
	}

	private PublicClanConquestSectorData(IPrimitiveData<string> clanId, IPrimitiveData<string> clanTag, IPrimitiveData<string> clanName, IPrimitiveData<ClanEmblemDescription> emblem, IPrimitiveData<int> clanBattleStartOffsetIndex)
	{
	}
}
