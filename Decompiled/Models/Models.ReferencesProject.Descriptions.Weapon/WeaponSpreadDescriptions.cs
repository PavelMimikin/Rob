using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponSpreadDescriptions
{
	private static readonly Enum<WeaponSpreadDescription> _enum;

	public static ReadOnlyEnum<WeaponSpreadDescription> Enum => null;

	public static WeaponSpreadDescription Jp7 { get; }

	public static WeaponSpreadDescription Dp9M1 { get; }

	public static WeaponSpreadDescription Dp9M2 { get; }

	public static WeaponSpreadDescription Kl545M1 { get; }

	public static WeaponSpreadDescription Kl545M2M3 { get; }

	public static WeaponSpreadDescription Cb45 { get; }

	public static WeaponSpreadDescription Shotgun { get; }

	public static WeaponSpreadDescription Rc556 { get; }

	public static WeaponSpreadDescription Starh { get; }

	public static WeaponSpreadDescription SrReaper { get; }

	public static WeaponSpreadDescription Pdw90 { get; }

	public static WeaponSpreadDescription ApScalar { get; }

	public static WeaponSpreadDescription Lbr44M1 { get; }

	public static WeaponSpreadDescription Lbr44M2 { get; }

	public static WeaponSpreadDescription Mc10 { get; }

	public static WeaponSpreadDescription Drm14M1 { get; }

	public static WeaponSpreadDescription Drm14M2 { get; }

	public static WeaponSpreadDescription Drm14M3 { get; }

	public static WeaponSpreadDescription Vulture50M1 { get; }

	public static WeaponSpreadDescription Vulture50M2 { get; }

	public static WeaponSpreadDescription LmgM2 { get; }

	public static WeaponSpreadDescription Ordr12 { get; }

	public static WeaponSpreadDescription Tag12K { get; }

	private static WeaponSpreadDescription New(string id, WeaponStateSpread movingStand, WeaponStateSpread movingCrouch, WeaponStateSpread stillStand, WeaponStateSpread stillCrouch, WeaponStateSpread inAir, WeaponStateSpread aimed, float shotInc, float tickDec)
	{
		return null;
	}
}
