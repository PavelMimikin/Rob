using Framework.Replication.Enum;
using Models.References.Character;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponDescriptions
{
	private static readonly Enum<WeaponDescription> _enum;

	public const int MaxCooldown = 1000;

	public static ReadOnlyEnum<WeaponDescription> Enum => null;

	public static WeaponDescription Jp7M1 { get; }

	public static WeaponDescription Jp7M2 { get; }

	public static WeaponDescription Jp7M3 { get; }

	public static WeaponDescription Dp9M1 { get; }

	public static WeaponDescription Dp9M2 { get; }

	public static WeaponDescription Kl545M1 { get; }

	public static WeaponDescription Kl545M2 { get; }

	public static WeaponDescription Kl545M3 { get; }

	public static WeaponDescription LmgM2 { get; }

	public static WeaponDescription Cb45M1 { get; }

	public static WeaponDescription Cb45M2 { get; }

	public static WeaponDescription Cb45M3 { get; }

	public static WeaponDescription Harris500M1 { get; }

	public static WeaponDescription Harris500M2 { get; }

	public static WeaponDescription Harris500M3 { get; }

	public static WeaponDescription Rc556M1 { get; }

	public static WeaponDescription Rc556M2 { get; }

	public static WeaponDescription Rc556M3 { get; }

	public static WeaponDescription StarhM1 { get; }

	public static WeaponDescription StarhM2 { get; }

	public static WeaponDescription StarhM3 { get; }

	public static WeaponDescription SrReaperM1 { get; }

	public static WeaponDescription SrReaperM2 { get; }

	public static WeaponDescription SrReaperM3 { get; }

	public static WeaponDescription Pdw90M1 { get; }

	public static WeaponDescription Pdw90M2 { get; }

	public static WeaponDescription Pdw90M3 { get; }

	public static WeaponDescription ApScalarM1 { get; }

	public static WeaponDescription ApScalarM2 { get; }

	public static WeaponDescription ApScalarM3 { get; }

	public static WeaponDescription Ordr12M1 { get; }

	public static WeaponDescription Ordr12M2 { get; }

	public static WeaponDescription Ordr12M3 { get; }

	public static WeaponDescription Lbr44M1 { get; }

	public static WeaponDescription Lbr44M2 { get; }

	public static WeaponDescription Tag12Km1 { get; }

	public static WeaponDescription Tag12Km2 { get; }

	public static WeaponDescription Tag12Km3 { get; }

	public static WeaponDescription Drm14M1 { get; }

	public static WeaponDescription Drm14M2 { get; }

	public static WeaponDescription Drm14M3 { get; }

	public static WeaponDescription Mc10M1 { get; }

	public static WeaponDescription Mc10M2 { get; }

	public static WeaponDescription Mc10M3 { get; }

	public static WeaponDescription Vulture50M1 { get; }

	public static WeaponDescription Vulture50M2 { get; }

	private static WeaponDescription New(string id, long shotCooldown, IWeaponDamage damage, float headDamageModifier, int magazine, long reloadPrecastTime, long reloadCastTime, long minReloadCastTime, long aimingInTime, long aimingOutTime, WeaponSpreadDescription spread, long takeInTime, WeaponCharacterSpeedDescription characterSpeed, WeaponShotPatternDescription hipShotPattern, WeaponShotPatternDescription aimedShotPattern, AmmoDescription ammo, BattleCharacterAnimatorMaskDescription meleeAttackCharacterAnimatorMaskMale, BattleCharacterAnimatorMaskDescription meleeAttackCharacterAnimatorMaskFemale, WeaponAimModeDescription thirdPersonAimMode, WeaponAimModeDescription firstPersonAimMode, bool isAutomatic, bool isPistolPose, WeaponReloadTypeDescription reloadType)
	{
		return null;
	}
}
