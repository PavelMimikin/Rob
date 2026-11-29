using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.KinematicObject;

namespace Models.Data;

public class KinematicObjectsControllerData : CompositeData
{
	public IPrimitiveData<KinematicObjectMovementStateDescription> State { get; }

	public IPrimitiveData<long> StateChangeOverTs { get; }

	public IPrimitiveData<long> StateChangeCooldownOverTs { get; }

	public KinematicObjectsControllerData(KinematicObjectsControllerDescription description)
	{
	}

	public KinematicObjectsControllerData(KinematicObjectsControllerDescription description, IPrimitiveData<KinematicObjectMovementStateDescription> state)
	{
	}
}
