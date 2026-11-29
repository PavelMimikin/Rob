using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatSetKinematicObjectsControllerStateChangeRequestMessage : Message
{
	private readonly IPrimitiveData<int> _kinematicObjectsControllerEntityId;

	public int KinematicObjectsControllerEntityId => 0;

	public override string Type => null;

	public CheatSetKinematicObjectsControllerStateChangeRequestMessage(int kinematicObjectsControllerEntityId)
	{
	}

	public CheatSetKinematicObjectsControllerStateChangeRequestMessage()
	{
	}
}
