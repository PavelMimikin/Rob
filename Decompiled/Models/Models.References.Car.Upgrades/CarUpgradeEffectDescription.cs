using References.Attributes;

namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class CarUpgradeEffectDescription
{
	public float ForwardMaxVelocity { get; }

	public float DriveForceAcceleration { get; }

	public float FwLongFrictionStiffness { get; }

	public float FwLatFrictionStiffness { get; }

	public float BwLongFrictionStiffness { get; }

	public float BwLatFrictionStiffness { get; }

	public float FwBlockFrictionStiffness { get; }

	public float BwBlockFrictionStiffness { get; }

	public CarUpgradeEffectDescription(float forwardMaxVelocity, float driveForceAcceleration, float fwLongFrictionStiffness, float fwLatFrictionStiffness, float bwLongFrictionStiffness, float bwLatFrictionStiffness, float fwBlockFrictionStiffness, float bwBlockFrictionStiffness)
	{
	}
}
