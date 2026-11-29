using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Laundering;

public class LaunderingTakeDirtyMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<int> _amount;

	public int EntityId => 0;

	public int Amount => 0;

	public override string Type => null;

	public LaunderingTakeDirtyMessage(int entityId, int amount)
	{
	}

	public LaunderingTakeDirtyMessage()
	{
	}
}
