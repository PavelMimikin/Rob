using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class BattleCharacterConfig
	{
		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsCharacterConfig _003CPhysicsCharacter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterSkeletonDeformationConfig _003CSkeletonDeformation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxHealth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCriticalHealth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TripodDescription _003CCameraStand_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TripodDescription _003CCameraCrouch_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCameraRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCameraRadiusCastAgainstTripodHandModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSprintTransitionTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSprintCooldownTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxSprintAngleDot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCrouchTransitionTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStartInventoryLinesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStartPocketsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpeed _003CEmptyHandsCharacterSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpeed _003CCargoCharacterSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpeed _003CKnockoutCharacterSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpeed _003CSwimmingCharacterSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CForwardSpeedMinCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSideSpeedMinCos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CJumpStartVelocityY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAirControlAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAirControlMaxVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWeaponSpreadMovingSqrThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCheatSprintModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBlockableShotRange_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CGrenadeThrowPositionStandOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CGrenadeThrowPositionCrouchOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDeathFromWaterOffsetY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSprintRelativeVelocityThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CMaxTimeFallingToRegister_003Ek__BackingField;

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public PhysicsCharacterConfig PhysicsCharacter
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsCharacter_003Ek__BackingField;
			}
		}

		public BattleCharacterSkeletonDeformationConfig SkeletonDeformation
		{
			[CompilerGenerated]
			get
			{
				return _003CSkeletonDeformation_003Ek__BackingField;
			}
		}

		public int MaxHealth
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxHealth_003Ek__BackingField;
			}
		}

		public int CriticalHealth
		{
			[CompilerGenerated]
			get
			{
				return _003CCriticalHealth_003Ek__BackingField;
			}
		}

		public TripodDescription CameraStand
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraStand_003Ek__BackingField;
			}
		}

		public TripodDescription CameraCrouch
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraCrouch_003Ek__BackingField;
			}
		}

		public float CameraRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraRadius_003Ek__BackingField;
			}
		}

		public float CameraRadiusCastAgainstTripodHandModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraRadiusCastAgainstTripodHandModifier_003Ek__BackingField;
			}
		}

		public long SprintTransitionTime
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintTransitionTime_003Ek__BackingField;
			}
		}

		public long SprintCooldownTime
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintCooldownTime_003Ek__BackingField;
			}
		}

		public float MaxSprintAngleDot
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSprintAngleDot_003Ek__BackingField;
			}
		}

		public long CrouchTransitionTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchTransitionTime_003Ek__BackingField;
			}
		}

		public int StartInventoryLinesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CStartInventoryLinesCount_003Ek__BackingField;
			}
		}

		public int StartPocketsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CStartPocketsCount_003Ek__BackingField;
			}
		}

		public CharacterSpeed EmptyHandsCharacterSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CEmptyHandsCharacterSpeed_003Ek__BackingField;
			}
		}

		public CharacterSpeed CargoCharacterSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoCharacterSpeed_003Ek__BackingField;
			}
		}

		public CharacterSpeed KnockoutCharacterSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutCharacterSpeed_003Ek__BackingField;
			}
		}

		public CharacterSpeed SwimmingCharacterSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingCharacterSpeed_003Ek__BackingField;
			}
		}

		public float ForwardSpeedMinCos
		{
			[CompilerGenerated]
			get
			{
				return _003CForwardSpeedMinCos_003Ek__BackingField;
			}
		}

		public float SideSpeedMinCos
		{
			[CompilerGenerated]
			get
			{
				return _003CSideSpeedMinCos_003Ek__BackingField;
			}
		}

		public float JumpStartVelocityY
		{
			[CompilerGenerated]
			get
			{
				return _003CJumpStartVelocityY_003Ek__BackingField;
			}
		}

		public float AirControlAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CAirControlAcceleration_003Ek__BackingField;
			}
		}

		public float AirControlMaxVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CAirControlMaxVelocity_003Ek__BackingField;
			}
		}

		public float WeaponSpreadMovingSqrThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSpreadMovingSqrThreshold_003Ek__BackingField;
			}
		}

		public float CheatSprintModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatSprintModifier_003Ek__BackingField;
			}
		}

		public float BlockableShotRange
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockableShotRange_003Ek__BackingField;
			}
		}

		public Vector3 GrenadeThrowPositionStandOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeThrowPositionStandOffset_003Ek__BackingField;
			}
		}

		public Vector3 GrenadeThrowPositionCrouchOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeThrowPositionCrouchOffset_003Ek__BackingField;
			}
		}

		public float DeathFromWaterOffsetY
		{
			[CompilerGenerated]
			get
			{
				return _003CDeathFromWaterOffsetY_003Ek__BackingField;
			}
		}

		public float SprintRelativeVelocityThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintRelativeVelocityThreshold_003Ek__BackingField;
			}
		}

		public BattleCharacterStaminaConfig Stamina
		{
			get
			{
				return null;
			}
		}

		public long MaxTimeFallingToRegister
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxTimeFallingToRegister_003Ek__BackingField;
			}
		}

		public BattleCharacterConfig(InteractDescription interactDescription, int maxHealth, int criticalHealth, long sprintTransitionTime, long sprintCooldownTime, float maxSprintAngleDot, long crouchTransitionTime, int startInventoryLinesCount, int startPocketsCount, float forwardSpeedMinCos, float sideSpeedMinCos, CharacterSpeed emptyHandsCharacterSpeed, CharacterSpeed cargoCharacterSpeed, CharacterSpeed knockoutCharacterSpeed, float airControlAcceleration, float airControlMaxVelocity, float jumpStartVelocityY, float weaponSpreadMovingSqrThreshold, float cheatSprintModifier, TripodDescription cameraStand, TripodDescription cameraCrouch, float blockableShotRange, float cameraRadius, float cameraRadiusCastAgainstTripodHandModifier, Vector3 grenadeThrowPositionStandOffset, Vector3 grenadeThrowPositionCrouchOffset, float deathFromWaterOffsetY, float sprintRelativeVelocityThreshold, CharacterSpeed swimmingCharacterSpeed, PhysicsCharacterConfig physicsCharacter, BattleCharacterSkeletonDeformationConfig skeletonDeformation, long maxTimeFallingToRegister)
		{
		}
	}
}
