using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class OpenBankAccountMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	public int EntityId => 0;

	public override string Type => null;

	public OpenBankAccountMessage(int entityId)
	{
	}

	public OpenBankAccountMessage()
	{
	}
}
