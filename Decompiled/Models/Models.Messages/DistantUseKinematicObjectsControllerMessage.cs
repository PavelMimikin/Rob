using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class DistantUseKinematicObjectsControllerMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	public int EntityId => 0;

	public override string Type => null;

	public DistantUseKinematicObjectsControllerMessage(int entityId)
	{
	}

	public DistantUseKinematicObjectsControllerMessage()
	{
	}
}
