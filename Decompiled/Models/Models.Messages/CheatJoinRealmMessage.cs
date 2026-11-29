using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatJoinRealmMessage : Message
{
	private readonly IPrimitiveData<int> _realmId;

	public int RealmId => 0;

	public override string Type => null;

	public CheatJoinRealmMessage(int realmId)
	{
	}

	public CheatJoinRealmMessage()
	{
	}
}
