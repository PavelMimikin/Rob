using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class JoinRealmMessage : Message
{
	private readonly IPrimitiveData<int> _realmId;

	public int RealmId => 0;

	public override string Type => null;

	public JoinRealmMessage(int realmId)
	{
	}

	public JoinRealmMessage()
	{
	}
}
