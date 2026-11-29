using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Party;

public class UserPartyInviteData : CompositeData
{
	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> Nickname { get; }

	public IPrimitiveData<long> EndTs { get; }

	public IPrimitiveData<string> PartyId { get; }

	public IPrimitiveData<string> ClanTag { get; }
}
