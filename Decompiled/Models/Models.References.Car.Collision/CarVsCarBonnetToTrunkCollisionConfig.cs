using References.Attributes;

namespace Models.References.Car.Collision;

[BinarySerializable]
public class CarVsCarBonnetToTrunkCollisionConfig
{
	public float DirectionLimit { get; }

	public float TurnWheelsMinSpeedSum { get; }

	public float TurnWheelsMinContactSpeed { get; }

	public long TurnWheelsDuration { get; }

	public CarVsCarBonnetToTrunkCollisionConfig(float directionLimit, float turnWheelsMinSpeedSum, float turnWheelsMinContactSpeed, long turnWheelsDuration)
	{
	}
}
