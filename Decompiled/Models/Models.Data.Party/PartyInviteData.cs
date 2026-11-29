using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Party;

public class PartyInviteData : CompositeData
{
	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> Nickname { get; }

	public IPrimitiveData<long> EndTs { get; }
}
