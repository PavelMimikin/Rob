using System;
using System.Runtime.CompilerServices;
using Models.References.Character;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CShotCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IWeaponDamage _003CDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRange_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSquaredRange_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHeadDamageModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMagazine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CReloadPrecastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CReloadCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponReloadTypeDescription> _003CReloadTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CMinReloadCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAimingInTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAimingOutTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponSpreadDescription> _003CSpreadFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponShotPatternDescription> _003CHipShotPatternFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponShotPatternDescription> _003CAimedShotPatternFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeInTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponCharacterSpeedDescription> _003CCharacterSpeedFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<AmmoDescription> _003CAmmoFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleCharacterAnimatorMaskDescription> _003CMeleeAttackCharacterAnimatorMaskMaleFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleCharacterAnimatorMaskDescription> _003CMeleeAttackCharacterAnimatorMaskFemaleFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponAimModeDescription> _003CThirdPersonAimModeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponAimModeDescription> _003CFirstPersonAimModeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsAutomatic_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPistolPose_003Ek__BackingField;

		public long ShotCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CShotCooldown_003Ek__BackingField;
			}
		}

		public IWeaponDamage Damage
		{
			[CompilerGenerated]
			get
			{
				return _003CDamage_003Ek__BackingField;
			}
		}

		public float Range
		{
			[CompilerGenerated]
			get
			{
				return _003CRange_003Ek__BackingField;
			}
		}

		public float SquaredRange
		{
			[CompilerGenerated]
			get
			{
				return _003CSquaredRange_003Ek__BackingField;
			}
		}

		public float HeadDamageModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadDamageModifier_003Ek__BackingField;
			}
		}

		public int Magazine
		{
			[CompilerGenerated]
			get
			{
				return _003CMagazine_003Ek__BackingField;
			}
		}

		public long ReloadPrecastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadPrecastTime_003Ek__BackingField;
			}
		}

		public long ReloadCastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadCastTime_003Ek__BackingField;
			}
		}

		public Func<WeaponReloadTypeDescription> ReloadTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadTypeFunc_003Ek__BackingField;
			}
		}

		public WeaponReloadTypeDescription ReloadType
		{
			get
			{
				return null;
			}
		}

		public long MinReloadCastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CMinReloadCastTime_003Ek__BackingField;
			}
		}

		public long AimingInTime
		{
			[CompilerGenerated]
			get
			{
				return _003CAimingInTime_003Ek__BackingField;
			}
		}

		public long AimingOutTime
		{
			[CompilerGenerated]
			get
			{
				return _003CAimingOutTime_003Ek__BackingField;
			}
		}

		public Func<WeaponSpreadDescription> SpreadFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSpreadFunc_003Ek__BackingField;
			}
		}

		public WeaponSpread Spread
		{
			get
			{
				return null;
			}
		}

		public Func<WeaponShotPatternDescription> HipShotPatternFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHipShotPatternFunc_003Ek__BackingField;
			}
		}

		public WeaponShotPatternDescription HipShotPattern
		{
			get
			{
				return null;
			}
		}

		public Func<WeaponShotPatternDescription> AimedShotPatternFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAimedShotPatternFunc_003Ek__BackingField;
			}
		}

		public WeaponShotPatternDescription AimedShotPattern
		{
			get
			{
				return null;
			}
		}

		public long TakeInTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeInTime_003Ek__BackingField;
			}
		}

		public Func<WeaponCharacterSpeedDescription> CharacterSpeedFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterSpeedFunc_003Ek__BackingField;
			}
		}

		public CharacterSpeed CharacterSpeed
		{
			get
			{
				return null;
			}
		}

		public Func<AmmoDescription> AmmoFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAmmoFunc_003Ek__BackingField;
			}
		}

		public AmmoDescription Ammo
		{
			get
			{
				return null;
			}
		}

		public Func<BattleCharacterAnimatorMaskDescription> MeleeAttackCharacterAnimatorMaskMaleFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackCharacterAnimatorMaskMaleFunc_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorMaskDescription MeleeAttackCharacterAnimatorMaskMale
		{
			get
			{
				return null;
			}
		}

		public Func<BattleCharacterAnimatorMaskDescription> MeleeAttackCharacterAnimatorMaskFemaleFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackCharacterAnimatorMaskFemaleFunc_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorMaskDescription MeleeAttackCharacterAnimatorMaskFemale
		{
			get
			{
				return null;
			}
		}

		public Func<WeaponAimModeDescription> ThirdPersonAimModeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CThirdPersonAimModeFunc_003Ek__BackingField;
			}
		}

		public WeaponAimModeDescription ThirdPersonAimMode
		{
			get
			{
				return null;
			}
		}

		public Func<WeaponAimModeDescription> FirstPersonAimModeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstPersonAimModeFunc_003Ek__BackingField;
			}
		}

		public WeaponAimModeDescription FirstPersonAimMode
		{
			get
			{
				return null;
			}
		}

		public bool IsAutomatic
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAutomatic_003Ek__BackingField;
			}
		}

		public bool IsPistolPose
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPistolPose_003Ek__BackingField;
			}
		}

		public int ReloadRoundsCount
		{
			get
			{
				return 0;
			}
		}

		public bool HasReloadPrecast
		{
			get
			{
				return false;
			}
		}

		public bool CanChangeAimMode
		{
			get
			{
				return false;
			}
		}

		public WeaponDescription(string id, int index, long shotCooldown, IWeaponDamage damage, float headDamageModifier, int magazine, long reloadPrecastTime, long reloadCastTime, long minReloadCastTime, long aimingInTime, long aimingOutTime, Func<WeaponSpreadDescription> spreadFunc, long takeInTime, Func<WeaponCharacterSpeedDescription> characterSpeedFunc, Func<WeaponShotPatternDescription> hipShotPatternFunc, Func<WeaponShotPatternDescription> aimedShotPatternFunc, Func<AmmoDescription> ammoFunc, Func<BattleCharacterAnimatorMaskDescription> meleeAttackCharacterAnimatorMaskMaleFunc, Func<BattleCharacterAnimatorMaskDescription> meleeAttackCharacterAnimatorMaskFemaleFunc, Func<WeaponAimModeDescription> thirdPersonAimModeFunc, Func<WeaponAimModeDescription> firstPersonAimModeFunc, bool isAutomatic, bool isPistolPose, Func<WeaponReloadTypeDescription> reloadTypeFunc)
			: base(null, 0)
		{
		}
	}
}
