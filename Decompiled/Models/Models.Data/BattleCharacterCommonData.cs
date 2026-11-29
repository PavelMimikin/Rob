using System.Numerics;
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

namespace Models.Data;

public class BattleCharacterCommonData : CompositeData
{
	public IPrimitiveData<PlayerRoleDescription> Role { get; }

	public IPrimitiveData<Vector3> Position { get; }

	public IPrimitiveData<Vector3> LookDirection { get; }

	public IPrimitiveData<float> Rx { get; }

	public IPrimitiveData<float> Ry { get; }

	public IPrimitiveData<float> Rz { get; }

	public IPrimitiveData<long> TurningStartTs { get; }

	public IPrimitiveData<bool> TurningToLeft { get; }

	public IPrimitiveData<float> TurningOriginalYaw { get; }

	public IPrimitiveData<bool> IsFiring { get; }

	public IPrimitiveData<long> ShotEndTs { get; }

	public IPrimitiveData<CharacterControllerStateDescription> CharacterControllerState { get; }

	public IPrimitiveData<byte> GroundSurfaceType { get; }

	public IPrimitiveData<bool> IsSprinting { get; }

	public IPrimitiveData<WeaponReloadStateDescription> ReloadState { get; }

	public IPrimitiveData<long> ReloadEndTs { get; }

	public IPrimitiveData<bool> IsBackgroundReload { get; }

	public IPrimitiveData<bool> IsCrouching { get; }

	public IPrimitiveData<long> CrouchTransitionEndTs { get; }

	public IPrimitiveData<InventoryItemDescription> ItemInHands { get; }

	public IPrimitiveData<long> QuickSlotSelectTs { get; }

	public IPrimitiveData<ItemActionTypeDescription> ItemActionType { get; }

	public IPrimitiveData<bool> ItemActionCastProcess { get; }

	public IPrimitiveData<long> ItemActionProcessEndTs { get; }

	public IPrimitiveData<bool> IsDead { get; }

	public IPrimitiveData<int> WeaponClickTickIndex { get; }

	public IPrimitiveData<int> VehicleEntityId { get; }

	public IPrimitiveData<VehicleSeatSlotDescription> VehicleSeatSlot { get; }

	public IPrimitiveData<BattleStanceDescription> BattleStance { get; }

	public IPrimitiveData<bool> IsArmed { get; }

	public CustomizationData Customization { get; }

	public IPrimitiveData<int> CustomizationVersion { get; }

	public IPrimitiveData<long> SurrenderTs { get; }

	public IPrimitiveData<long> SurrenderCommandTs { get; }

	public IPrimitiveData<long> ArrestTs { get; }

	public IPrimitiveData<ArrestStateDescription> ArrestState { get; }

	public IPrimitiveData<long> UncuffBySomeoneTs { get; }

	public IPrimitiveData<long> ThreatenTs { get; }

	public IPrimitiveData<long> MeleeAttackHitTs { get; }

	public IPrimitiveData<long> KnockoutEndTs { get; }

	public IPrimitiveData<KnockoutPhaseDescription> KnockoutPhase { get; }

	public IPrimitiveData<int> KnockoutHitDirectionSectorIndex { get; }

	public IPrimitiveData<long> ReviveEndTs { get; }

	public IPrimitiveData<long> BreakColliderHitTs { get; }

	public IPrimitiveData<CopCustomizeDescription> CopCustomize { get; }

	public IPrimitiveData<long> KnockdownEndTs { get; }

	public IPrimitiveData<bool> IsKnockedForward { get; }

	public IPrimitiveData<long> EmotionEndTs { get; }

	public IPrimitiveData<EmotionDescription> Emotion { get; }

	public IPrimitiveData<int> ProlongedInteractionEntityId { get; }

	public IPrimitiveData<long> ProlongedInteractionEndTs { get; }

	public IPrimitiveData<MutuallyExclusiveProcessesDescription> MutuallyExclusiveProcess { get; }

	public CargoData Cargo { get; }

	public IPrimitiveData<BlindedEffectDescription> BlindedEffect { get; }

	public IPrimitiveData<WeaponSkinDescription> CurrentWeaponSkin { get; }

	public IPrimitiveData<BattleCharacterAnimatorStateDescription> AnimatorState { get; }

	public IPrimitiveData<BlendTreeMotionTime> AnimatorLastMotionTime { get; }

	public IPrimitiveData<long> AnimatorNativeMotionTimeLastUpdateTs { get; }

	public IPrimitiveData<long> AnimatorNativeMotionTimeDuration { get; }

	public IPrimitiveData<int> AnimatorNativeMotionTimeValueQuantized { get; }

	public IPrimitiveData<long> ImmuneEndTs { get; }

	public IPrimitiveData<bool> IsLeftShoulderView { get; }

	public IPrimitiveData<bool> HasMovementIntention { get; }

	public IPrimitiveData<int> BribeCoinsAmount { get; }

	public IPrimitiveData<long> TimeFalling { get; }
}
