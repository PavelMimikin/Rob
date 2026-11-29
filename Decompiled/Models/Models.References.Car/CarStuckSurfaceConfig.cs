using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarStuckSurfaceConfig
{
	public float LinearVelocityDamping { get; }

	public float AngularVelocityDamping { get; }

	public float StuckLinearVelocity { get; }

	public float SqrStuckLinearVelocity { get; }

	public byte StuckSurfaceType { get; }

	public CarStuckSurfaceConfig(float linearVelocityDamping, float angularVelocityDamping, float stuckLinearVelocity, byte stuckSurfaceType)
	{
	}

	public bool IsStuckSurfaceType(byte surfaceType)
	{
		return false;
	}
}
