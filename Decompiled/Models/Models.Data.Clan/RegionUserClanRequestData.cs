using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Clan;

public class RegionUserClanRequestData : CompositeData
{
	public IPrimitiveData<string> ClanId { get; }

	public IPrimitiveData<long> ExpirationTs { get; }
}
