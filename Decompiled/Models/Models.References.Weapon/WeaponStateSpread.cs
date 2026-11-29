using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponStateSpread
{
	public float Min { get; }

	public float Max { get; }

	public WeaponStateSpread(float min, float max)
	{
	}
}
