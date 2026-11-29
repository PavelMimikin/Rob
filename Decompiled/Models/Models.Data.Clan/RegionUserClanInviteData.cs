using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan;

public class RegionUserClanInviteData : CompositeData
{
	public IPrimitiveData<string> ClanId { get; }

	public IPrimitiveData<string> ClanName { get; }

	public IPrimitiveData<string> Tag { get; }

	public IPrimitiveData<ClanEmblemDescription> Emblem { get; }

	public IPrimitiveData<string> UserName { get; }

	public IPrimitiveData<long> ExpirationTs { get; }
}
