using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponShotPattern
{
	public float MandatoryYaw { get; }

	public float MandatoryPitch { get; }

	public float RandomYaw { get; }

	public float RandomPitch { get; }

	public WeaponShotPattern(float mandatoryYaw = 0f, float mandatoryPitch = 0f, float randomYaw = 0f, float randomPitch = 0f)
	{
	}
}
