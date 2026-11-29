using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class CharacterControllerData : CompositeData
{
	public IPrimitiveData<float> LastInputVelocityX { get; }

	public IPrimitiveData<float> LastInputVelocityY { get; }

	public IPrimitiveData<float> LastInputVelocityZ { get; }

	public IPrimitiveData<float> AirVelocityY { get; }

	public IPrimitiveData<float> AirControlVelocityX { get; }

	public IPrimitiveData<float> AirControlVelocityZ { get; }

	public IPrimitiveData<float> CapsuleColliderRadius { get; }

	public IPrimitiveData<float> CapsuleColliderLength { get; }

	public IPrimitiveData<float> CapsuleColliderDistanceToGround { get; }

	public IPrimitiveData<byte> StuckInFallingStateCounter { get; }
}
