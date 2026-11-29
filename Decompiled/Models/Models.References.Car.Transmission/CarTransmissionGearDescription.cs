using References.Attributes;

namespace Models.References.Car.Transmission;

[BinarySerializable]
public class CarTransmissionGearDescription
{
	public float ShiftDownVelocityNormalized { get; }

	public float ShiftUpVelocityNormalized { get; }

	public float AccelerationNormalized { get; }

	public CarTransmissionGearDescription(float accelerationNormalized, float shiftDownVelocityNormalized, float shiftUpVelocityNormalized)
	{
	}
}
