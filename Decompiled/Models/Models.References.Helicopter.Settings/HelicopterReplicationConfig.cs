using References.Attributes;

namespace Models.References.Helicopter.Settings;

[BinarySerializable]
public class HelicopterReplicationConfig
{
	public int ThrustInputMaxAbsValue { get; }

	public int ThrustInputMinValue { get; }

	public int ThrustInputMaxValue { get; }

	public int TiltInputMaxAbsValue { get; }

	public int TiltInputMinValue { get; }

	public int TiltInputMaxValue { get; }

	public int RotationInputMaxAbsValue { get; }

	public int RotationInputMinValue { get; }

	public int RotationInputMaxValue { get; }

	public HelicopterReplicationConfig(int thrustInputMaxAbsValue, int tiltInputMaxAbsValue, int rotationInputMaxAbsValue)
	{
	}
}
