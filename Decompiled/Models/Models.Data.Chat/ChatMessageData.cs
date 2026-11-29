using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Chat;

public class ChatMessageData : CompositeData
{
	public IPrimitiveData<long> Ts { get; }

	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> Name { get; }

	public IPrimitiveData<string> ClanTag { get; }

	public IPrimitiveData<string> Message { get; }
}
