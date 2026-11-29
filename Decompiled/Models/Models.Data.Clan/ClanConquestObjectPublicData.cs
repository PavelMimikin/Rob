using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan;

public class ClanConquestObjectPublicData : CompositeData
{
	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<string> ClanName { get; }

	public IPrimitiveData<ClanEmblemDescription> Emblem { get; }

	public IPrimitiveData<int> ClanBattleStartOffsetIndex { get; }

	public ClanConquestObjectPublicData(ClanConquestObjectData data)
	{
	}

	public ClanConquestObjectPublicData()
	{
	}
}
