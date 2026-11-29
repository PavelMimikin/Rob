using References.Attributes;

namespace Models.References.Car.Transmission;

[BinarySerializable]
public class CarTransmissionConfig
{
	public int MaxForwardGearsCount { get; }

	public int MaxGearsCount { get; }

	public int ReverseGear { get; }

	public int FirstGear { get; }

	public float ReverseGearStartVelocity { get; }

	public float AirResistanceMinAcceleration { get; }

	public float AirResistanceMaxAcceleration { get; }

	public CarTransmissionConfig(int maxForwardGearsCount, int reverseGear, int firstGear, float reverseGearStartVelocity, float airResistanceMinAcceleration, float airResistanceMaxAcceleration)
	{
	}
}
