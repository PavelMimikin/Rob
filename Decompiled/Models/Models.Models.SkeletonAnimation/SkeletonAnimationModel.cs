using System.Numerics;
using Models.Models.Armed;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleStance;
using Models.Models.BecomeRobber;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterCargo;
using Models.Models.Crouch;
using Models.Models.CustomizationModel;
using Models.Models.Emotion;
using Models.Models.InVehicle;
using Models.Models.ItemActionProcess;
using Models.Models.Knockdown;
using Models.Models.Knockout;
using Models.Models.LookDirection;
using Models.Models.MeleeAttack;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.Models.Skeleton;
using Models.Models.Surrender;
using Models.Models.ThrowableItem;
using Models.Models.TransformModel;
using Models.Models.UsableItem;
using Models.Models.WeaponModel;
using Models.Models.WorldEntities;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Character.Customizer;
using Models.References.Emotion;

namespace Models.Models.SkeletonAnimation;

public class SkeletonAnimationModel
{
	private readonly ITransformModel _transformModel;

	private readonly BattleCharacterSkeletonDeformationConfig _battleCharacterSkeletonDeformationDescription;

	private readonly CrouchModel _crouchModel;

	private readonly LookDirectionModel _lookDirectionModel;

	private readonly IPrimitiveModel<bool> _isSprintingModel;

	private readonly IWeaponModel _weaponModel;

	private readonly BattleStanceModel _battleStanceModel;

	private readonly ArmedModel _armedModel;

	private readonly UsableItemModel _usableItemModel;

	private readonly ThrowableItemModel _throwableItemModel;

	private readonly IBattleCharacterStateModel _battleCharacterStateModel;

	private readonly ArrestTargetModel _arrestTargetModel;

	private readonly BecomeRobberModel _becomeRobberModel;

	private readonly InVehicleModel _inVehicleModel;

	private readonly KnockdownModel _knockdownModel;

	private readonly CharacterCargoModel _cargoModel;

	private readonly ItemActionProcessModel _itemActionProcessModel;

	private readonly ICustomizationModel _customizationModel;

	private readonly KnockoutModel _knockoutModel;

	private readonly MeleeAttackModel _meleeAttackModel;

	private readonly BreakColliderModel _breakColliderModel;

	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

	private readonly EmotionModel _emotionModel;

	private readonly SurrenderStateModel _surrenderStateModel;

	private readonly ProlongedInteractionModel _prolongedInteractionModel;

	private readonly IPrimitiveModel<PlayerRoleDescription> _role;

	private readonly IPrimitiveModel<long> _timerFalling;

	public float RelativeVelocity { get; set; }

	public Vector2 RelativeVelocityDirection { get; set; }

	public Vector2 MoveModePrev { get; set; }

	public Vector2 MoveMode { get; set; }

	public float Sprint { get; set; }

	public float Crouch { get; set; }

	public Vector3 Deformation { get; set; }

	public SkeletonAnimationModel(BattleCharacterConfig battleCharacterConfig, ITransformModel transformModel, CrouchModel crouchModel, LookDirectionModel lookDirectionModel, IPrimitiveModel<bool> isSprintingModel, IWeaponModel weaponModel, BattleStanceModel battleStanceModel, ArmedModel armedModel, UsableItemModel usableItemModel, IBattleCharacterStateModel battleCharacterStateModel, ArrestTargetModel arrestTargetModel, BecomeRobberModel becomeRobberModel, InVehicleModel inVehicleModel, KnockdownModel knockdownModel, CharacterCargoModel cargoModel, ThrowableItemModel throwableItemModel, ItemActionProcessModel itemActionProcessModel, ICustomizationModel customizationModel, KnockoutModel knockoutModel, MeleeAttackModel meleeAttackModel, BreakColliderModel breakColliderModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, EmotionModel emotionModel, SurrenderStateModel surrenderStateModel, ProlongedInteractionModel prolongedInteractionModel, IPrimitiveModel<PlayerRoleDescription> role, IPrimitiveModel<long> timerFalling)
	{
	}

	public BattleCharacterAnimatorStateDescription GetAnimatorState(long now, float dt, BattleCharacterAnimatorStateDescription prevState, float prevNativeMotionTimeValue, WorldEntitiesModel worldEntitiesModel)
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorInVehicleState(WorldEntitiesModel worldEntitiesModel, long now)
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorKnockoutInState()
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorSwimmingState(BattleCharacterAnimatorStateDescription prevState, float prevNativeMotionTimeValue)
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorArrestingState(long now)
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorKnockdownState()
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorBecomeRobberState(long now)
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorUseItemCastAndPostCastSpecialState()
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetEmotionState(long now)
	{
		return null;
	}

	private BattleCharacterAnimatorStateDescription GetAnimatorMovementState(BattleCharacterAnimatorStateDescription prevState, float prevNativeMotionTimeValue)
	{
		return null;
	}

	public bool TryGetSpineAdaptationMask(out Quaternion adaptedRotation)
	{
		adaptedRotation = default;
		return false;
	}

	public BattleCharacterAnimatorMaskDescription GetAnimatorMask(long now, WorldEntitiesModel worldEntitiesModel)
	{
		return null;
	}

	public bool IsBecomeRobberPreCastStateByData(long now)
	{
		return false;
	}

	public bool IsBecomeRobberPostCastStateByData(long now)
	{
		return false;
	}

	public CharacterSexDescription CalculateSexByData()
	{
		return null;
	}

	public EmotionDescription CalculateEmotionByData()
	{
		return null;
	}

	public bool IsEmotionPrecast(long now)
	{
		return false;
	}

	public Quaternion GetSkeletonWorldOrientation()
	{
		return default;
	}

	public Quaternion GetLookRotationByData()
	{
		return default;
	}

	public void ResetOnRespawn()
	{
	}

	public Vector3 GetSkeletonBodyDeformationMod(in Vector3 currentDeformation, float crouch, float dt)
	{
		return default;
	}

	public Quaternion GetSkeletonBodyDeformation(float lookYaw, float yaw, float pitch, in Vector3 deformationMod)
	{
		return default;
	}

	public Quaternion GetSkeletonBodyDeformationByData(in Vector3 deformationMod)
	{
		return default;
	}

	public void ApplyBodyDeformation(SkeletonModel skeletonModel, in Quaternion deformation2, in Quaternion deformation3)
	{
	}

	public float GetNeckDeformationWeight(float currentWeight, float relativeVelocity, float dt)
	{
		return 0f;
	}

	public float GetHeadDeformationWeight(float currentWeight, float relativeVelocity, float dt)
	{
		return 0f;
	}

	private float GetHeadTargetWeight(float relativeVelocity)
	{
		return 0f;
	}

	public Quaternion LimitHeadLookRotation(in Quaternion bodyWorldOrientation, in Quaternion lookRotation)
	{
		return default;
	}

	public Quaternion GetNeckDeformation(in Quaternion oldRotation, in Quaternion lookRotation, float headDeformationWeight)
	{
		return default;
	}

	public void ApplyNeckDeformation(SkeletonModel skeletonModel, in Quaternion diff)
	{
	}

	public Quaternion GetHeadDeformation(in Quaternion oldRotation, in Quaternion lookRotation, float headDeformationWeight)
	{
		return default;
	}

	public void ApplyHeadDeformation(SkeletonModel skeletonModel, in Quaternion diff)
	{
	}
}
