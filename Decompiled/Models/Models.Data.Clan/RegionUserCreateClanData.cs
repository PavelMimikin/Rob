using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan;

public class RegionUserCreateClanData : CompositeData
{
	public IPrimitiveData<ClanEnterTypeDescription> EnterType { get; }

	public IPrimitiveData<ClanLanguageDescription> Language { get; }

	public IPrimitiveData<ClanEmblemDescription> Emblem { get; }

	public IPrimitiveData<string> Description { get; }
}
