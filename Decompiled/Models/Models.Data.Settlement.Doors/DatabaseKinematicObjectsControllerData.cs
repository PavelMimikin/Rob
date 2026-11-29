using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.KinematicObject;

namespace Models.Data.Settlement.Doors;

public class DatabaseKinematicObjectsControllerData : CompositeData
{
	public IPrimitiveData<KinematicObjectMovementStateDescription> State { get; }
}
