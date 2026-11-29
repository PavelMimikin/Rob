using Framework.Replication.Data.Primitive;
using Models.Data.Options;
using Models.Utils.Data.Option;

namespace Models.Data.Clan;

public class ClanRequestData : OptionCompositeData<RoomDataOption>
{
	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> Name { get; }

	public IPrimitiveData<long> ExpirationTs { get; }
}
