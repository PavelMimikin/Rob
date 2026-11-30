using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.HitBox.MotionTime;
using Models.References;
using Models.References.Arrest;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Cop;
using Models.References.Emotion;
using Models.References.Grenade.BlindedEffect;
using Models.References.Inventory;
using Models.References.Knockout;
using Models.References.Vehicle.Seat;
using Models.References.Weapon;

namespace Models.Data
{
	public class BattleCharacterCommonData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<PlayerRoleDescription> _003CRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<Vector3> _003CLookDirection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CRx_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CRy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CRz_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTurningStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CTurningToLeft_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CTurningOriginalYaw_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsFiring_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CShotEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CharacterControllerStateDescription> _003CCharacterControllerState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<byte> _003CGroundSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSprinting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<WeaponReloadStateDescription> _003CReloadState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CReloadEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsBackgroundReload_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsCrouching_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCrouchTransitionEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<InventoryItemDescription> _003CItemInHands_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CQuickSlotSelectTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ItemActionTypeDescription> _003CItemActionType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CItemActionCastProcess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CItemActionProcessEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsDead_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CWeaponClickTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CVehicleEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleSeatSlotDescription> _003CVehicleSeatSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattleStanceDescription> _003CBattleStance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsArmed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizationData _003CCustomization_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCustomizationVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSurrenderTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSurrenderCommandTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CArrestTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ArrestStateDescription> _003CArrestState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CUncuffBySomeoneTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CThreatenTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CMeleeAttackHitTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CKnockoutEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<KnockoutPhaseDescription> _003CKnockoutPhase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CKnockoutHitDirectionSectorIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CReviveEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CBreakColliderHitTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CopCustomizeDescription> _003CCopCustomize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CKnockdownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsKnockedForward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEmotionEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<EmotionDescription> _003CEmotion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CProlongedInteractionEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CProlongedInteractionEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<MutuallyExclusiveProcessesDescription> _003CMutuallyExclusiveProcess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoData _003CCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BlindedEffectDescription> _003CBlindedEffect_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<WeaponSkinDescription> _003CCurrentWeaponSkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattleCharacterAnimatorStateDescription> _003CAnimatorState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BlendTreeMotionTime> _003CAnimatorLastMotionTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CAnimatorNativeMotionTimeLastUpdateTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CAnimatorNativeMotionTimeDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CAnimatorNativeMotionTimeValueQuantized_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CImmuneEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLeftShoulderView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasMovementIntention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CBribeCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CTimeFalling_003Ek__BackingField;

		public IPrimitiveData<PlayerRoleDescription> Role
		{
			[CompilerGenerated]
			get
			{
				return _003CRole_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public IPrimitiveData<Vector3> LookDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CLookDirection_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> Rx
		{
			[CompilerGenerated]
			get
			{
				return _003CRx_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> Ry
		{
			[CompilerGenerated]
			get
			{
				return _003CRy_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> Rz
		{
			[CompilerGenerated]
			get
			{
				return _003CRz_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> TurningStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTurningStartTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> TurningToLeft
		{
			[CompilerGenerated]
			get
			{
				return _003CTurningToLeft_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> TurningOriginalYaw
		{
			[CompilerGenerated]
			get
			{
				return _003CTurningOriginalYaw_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsFiring
		{
			[CompilerGenerated]
			get
			{
				return _003CIsFiring_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ShotEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CShotEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CharacterControllerStateDescription> CharacterControllerState
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControllerState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<byte> GroundSurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundSurfaceType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSprinting
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSprinting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<WeaponReloadStateDescription> ReloadState
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ReloadEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsBackgroundReload
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBackgroundReload_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsCrouching
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCrouching_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CrouchTransitionEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchTransitionEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<InventoryItemDescription> ItemInHands
		{
			[CompilerGenerated]
			get
			{
				return _003CItemInHands_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> QuickSlotSelectTs
		{
			[CompilerGenerated]
			get
			{
				return _003CQuickSlotSelectTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ItemActionTypeDescription> ItemActionType
		{
			[CompilerGenerated]
			get
			{
				return _003CItemActionType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ItemActionCastProcess
		{
			[CompilerGenerated]
			get
			{
				return _003CItemActionCastProcess_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ItemActionProcessEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CItemActionProcessEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsDead
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDead_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> WeaponClickTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponClickTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> VehicleEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleSeatSlotDescription> VehicleSeatSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSeatSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BattleStanceDescription> BattleStance
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleStance_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsArmed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsArmed_003Ek__BackingField;
			}
		}

		public CustomizationData Customization
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomization_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CustomizationVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SurrenderTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SurrenderCommandTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderCommandTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ArrestTs
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ArrestStateDescription> ArrestState
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> UncuffBySomeoneTs
		{
			[CompilerGenerated]
			get
			{
				return _003CUncuffBySomeoneTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ThreatenTs
		{
			[CompilerGenerated]
			get
			{
				return _003CThreatenTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> MeleeAttackHitTs
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackHitTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> KnockoutEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<KnockoutPhaseDescription> KnockoutPhase
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutPhase_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> KnockoutHitDirectionSectorIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutHitDirectionSectorIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ReviveEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CReviveEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> BreakColliderHitTs
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakColliderHitTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CopCustomizeDescription> CopCustomize
		{
			[CompilerGenerated]
			get
			{
				return _003CCopCustomize_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> KnockdownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsKnockedForward
		{
			[CompilerGenerated]
			get
			{
				return _003CIsKnockedForward_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EmotionEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<EmotionDescription> Emotion
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ProlongedInteractionEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongedInteractionEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ProlongedInteractionEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongedInteractionEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<MutuallyExclusiveProcessesDescription> MutuallyExclusiveProcess
		{
			[CompilerGenerated]
			get
			{
				return _003CMutuallyExclusiveProcess_003Ek__BackingField;
			}
		}

		public CargoData Cargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCargo_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BlindedEffectDescription> BlindedEffect
		{
			[CompilerGenerated]
			get
			{
				return _003CBlindedEffect_003Ek__BackingField;
			}
		}

		public IPrimitiveData<WeaponSkinDescription> CurrentWeaponSkin
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentWeaponSkin_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BattleCharacterAnimatorStateDescription> AnimatorState
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimatorState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BlendTreeMotionTime> AnimatorLastMotionTime
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimatorLastMotionTime_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> AnimatorNativeMotionTimeLastUpdateTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimatorNativeMotionTimeLastUpdateTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> AnimatorNativeMotionTimeDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimatorNativeMotionTimeDuration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> AnimatorNativeMotionTimeValueQuantized
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimatorNativeMotionTimeValueQuantized_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ImmuneEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CImmuneEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLeftShoulderView
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLeftShoulderView_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasMovementIntention
		{
			[CompilerGenerated]
			get
			{
				return _003CHasMovementIntention_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> BribeCoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CBribeCoinsAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> TimeFalling
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeFalling_003Ek__BackingField;
			}
		}
	}
}
