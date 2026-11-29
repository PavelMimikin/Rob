using System;
using Models.References.Character;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponDescription : MyEnumItem
{
	public long ShotCooldown { get; }

	public IWeaponDamage Damage { get; }

	public float Range { get; }

	public float SquaredRange { get; }

	public float HeadDamageModifier { get; }

	public int Magazine { get; }

	public long ReloadPrecastTime { get; }

	public long ReloadCastTime { get; }

	public Func<WeaponReloadTypeDescription> ReloadTypeFunc { get; }

	public WeaponReloadTypeDescription ReloadType => null;

	public long MinReloadCastTime { get; }

	public long AimingInTime { get; }

	public long AimingOutTime { get; }

	public Func<WeaponSpreadDescription> SpreadFunc { get; }

	public WeaponSpread Spread => null;

	public Func<WeaponShotPatternDescription> HipShotPatternFunc { get; }

	public WeaponShotPatternDescription HipShotPattern => null;

	public Func<WeaponShotPatternDescription> AimedShotPatternFunc { get; }

	public WeaponShotPatternDescription AimedShotPattern => null;

	public long TakeInTime { get; }

	public Func<WeaponCharacterSpeedDescription> CharacterSpeedFunc { get; }

	public CharacterSpeed CharacterSpeed => null;

	public Func<AmmoDescription> AmmoFunc { get; }

	public AmmoDescription Ammo => null;

	public Func<BattleCharacterAnimatorMaskDescription> MeleeAttackCharacterAnimatorMaskMaleFunc { get; }

	public BattleCharacterAnimatorMaskDescription MeleeAttackCharacterAnimatorMaskMale => null;

	public Func<BattleCharacterAnimatorMaskDescription> MeleeAttackCharacterAnimatorMaskFemaleFunc { get; }

	public BattleCharacterAnimatorMaskDescription MeleeAttackCharacterAnimatorMaskFemale => null;

	public Func<WeaponAimModeDescription> ThirdPersonAimModeFunc { get; }

	public WeaponAimModeDescription ThirdPersonAimMode => null;

	public Func<WeaponAimModeDescription> FirstPersonAimModeFunc { get; }

	public WeaponAimModeDescription FirstPersonAimMode => null;

	public bool IsAutomatic { get; }

	public bool IsPistolPose { get; }

	public int ReloadRoundsCount => 0;

	public bool HasReloadPrecast => false;

	public bool CanChangeAimMode => false;

	public WeaponDescription(string id, int index, long shotCooldown, IWeaponDamage damage, float headDamageModifier, int magazine, long reloadPrecastTime, long reloadCastTime, long minReloadCastTime, long aimingInTime, long aimingOutTime, Func<WeaponSpreadDescription> spreadFunc, long takeInTime, Func<WeaponCharacterSpeedDescription> characterSpeedFunc, Func<WeaponShotPatternDescription> hipShotPatternFunc, Func<WeaponShotPatternDescription> aimedShotPatternFunc, Func<AmmoDescription> ammoFunc, Func<BattleCharacterAnimatorMaskDescription> meleeAttackCharacterAnimatorMaskMaleFunc, Func<BattleCharacterAnimatorMaskDescription> meleeAttackCharacterAnimatorMaskFemaleFunc, Func<WeaponAimModeDescription> thirdPersonAimModeFunc, Func<WeaponAimModeDescription> firstPersonAimModeFunc, bool isAutomatic, bool isPistolPose, Func<WeaponReloadTypeDescription> reloadTypeFunc)
		: base(null, 0)
	{
	}
}
