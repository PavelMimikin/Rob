using Framework.Replication.Enum;
using Models.References;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponAimCameraDescriptions
{
	private static readonly Enum<WeaponAimCameraDescription> _enum;

	public static ReadOnlyEnum<WeaponAimCameraDescription> Enum => null;

	public static WeaponAimCameraDescription DefaultThirdPerson { get; }

	public static WeaponAimCameraDescription Rc556 { get; }

	public static WeaponAimCameraDescription Ordr12 { get; }

	public static WeaponAimCameraDescription Jp7 { get; }

	public static WeaponAimCameraDescription Kl545 { get; }

	public static WeaponAimCameraDescription Cb45 { get; }

	public static WeaponAimCameraDescription Harris500 { get; }

	public static WeaponAimCameraDescription Starh { get; }

	public static WeaponAimCameraDescription SrReaper { get; }

	public static WeaponAimCameraDescription Pdw90 { get; }

	public static WeaponAimCameraDescription ApScalar { get; }

	public static WeaponAimCameraDescription Tag12 { get; }

	public static WeaponAimCameraDescription Drm14 { get; }

	public static WeaponAimCameraDescription Mc10 { get; }

	public static WeaponAimCameraDescription Lmg { get; }

	private static WeaponAimCameraDescription New(string id, TripodDescription stand, TripodDescription crouch)
	{
		return null;
	}
}
