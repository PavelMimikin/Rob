using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponShotPositionDescription
{
	public TripodDescription Stand { get; }

	public TripodDescription Crouch { get; }

	public static WeaponShotPositionDescription Jp7 { get; }

	public static WeaponShotPositionDescription Dp9 { get; }

	public static WeaponShotPositionDescription Kl545 { get; }

	public static WeaponShotPositionDescription Cb45 { get; }

	public static WeaponShotPositionDescription Harris500 { get; }

	public static WeaponShotPositionDescription Rc556 { get; }

	public static WeaponShotPositionDescription Starh { get; }

	public static WeaponShotPositionDescription SrReaper { get; }

	public static WeaponShotPositionDescription Pdw90 { get; }

	public static WeaponShotPositionDescription ApScalar { get; }

	public static WeaponShotPositionDescription Ordr12 { get; }

	public static WeaponShotPositionDescription Lbr44 { get; }

	public static WeaponShotPositionDescription Tag12 { get; }

	public static WeaponShotPositionDescription Drm14 { get; }

	public static WeaponShotPositionDescription Mc10 { get; }

	public static WeaponShotPositionDescription Vulture50 { get; }

	public static WeaponShotPositionDescription Lmg { get; }

	public WeaponShotPositionDescription(TripodDescription stand, TripodDescription crouch)
	{
	}
}
