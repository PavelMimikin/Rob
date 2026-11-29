using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Chat;

public class PrivateChatUserData : CompositeData
{
	public IPrimitiveData<long> Ts { get; }

	public IPrimitiveData<string> Name { get; }
}
