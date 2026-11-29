using References.Attributes;

namespace Models.References.Car.Collision;

[BinarySerializable]
public class CarVsCharacterCollisionKnockdownConfig
{
	public float CharacterStartImpulseSpeed { get; }

	public CarVsCharacterCollisionKnockdownConfig(float characterStartImpulseSpeed)
	{
	}
}
