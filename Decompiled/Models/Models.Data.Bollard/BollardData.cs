using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.KinematicObject;

namespace Models.Data.Bollard;

public class BollardData : CompositeData
{
	public IPrimitiveData<KinematicObjectMovementStateDescription> State { get; }

	public IPrimitiveData<long> CooldownTs { get; }
}
