using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponSpread
{
	public WeaponStateSpread MovingStand { get; }

	public WeaponStateSpread MovingCrouch { get; }

	public WeaponStateSpread StillStand { get; }

	public WeaponStateSpread StillCrouch { get; }

	public WeaponStateSpread Aimed { get; }

	public WeaponStateSpread InAir { get; }

	public float ShotInc { get; }

	public float TickDec { get; }

	public WeaponSpread(WeaponStateSpread movingStand, WeaponStateSpread movingCrouch, WeaponStateSpread stillStand, WeaponStateSpread stillCrouch, WeaponStateSpread inAir, float shotInc, float tickDec, WeaponStateSpread aimed)
	{
	}
}
