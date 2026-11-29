using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Laundering;

public class LaunderingSetActiveMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<bool> _active;

	public int EntityId => 0;

	public bool Active => false;

	public override string Type => null;

	public LaunderingSetActiveMessage(int entityId, bool active)
	{
	}

	public LaunderingSetActiveMessage()
	{
	}
}
