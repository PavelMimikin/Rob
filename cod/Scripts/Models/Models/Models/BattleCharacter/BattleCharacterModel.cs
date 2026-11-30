using System.Runtime.CompilerServices;
using Models.ClientNotification.ClientNotificationsCollection;
using Models.Data;
using Models.Models.Aoi.EntityAoi;
using Models.Models.Armed;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacterAnimator;
using Models.Models.BattleCharacterCarInput;
using Models.Models.BattleCharacterContactEventsModel;
using Models.Models.BattleCharacterHelicopterInput;
using Models.Models.BattleCharacterLootNotification;
using Models.Models.BattleCharacterPrivate;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BattleStance;
using Models.Models.BecomeRobber;
using Models.Models.BodyId;
using Models.Models.BreakeColliderModel;
using Models.Models.Bribe;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.ChangeRoleTickIndex;
using Models.Models.CharacterCargo;
using Models.Models.CharacterControllerGround;
using Models.Models.CharacterControllerWater;
using Models.Models.CharacterExit;
using Models.Models.CharacterImmuneState;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.CharacterSpeed;
using Models.Models.CharacterValidation;
using Models.Models.CharacterVelocity;
using Models.Models.CopCustomize;
using Models.Models.Crouch;
using Models.Models.CustomizationModel;
using Models.Models.CustomizationVersionModel;
using Models.Models.DamageImmune;
using Models.Models.Deserter;
using Models.Models.DesiredYaw;
using Models.Models.Emotion;
using Models.Models.EnterLeaveVehicleRequest;
using Models.Models.EventModel;
using Models.Models.Events;
using Models.Models.Fire;
using Models.Models.GroundConstraints;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;
using Models.Models.InVehicle;
using Models.Models.Input;
using Models.Models.Inputs;
using Models.Models.ItemActionProcess;
using Models.Models.ItemInHands;
using Models.Models.Knockdown;
using Models.Models.KnockdownLeaveState;
using Models.Models.Knockout;
using Models.Models.LastLookDirection;
using Models.Models.LastPosition;
using Models.Models.LookDirection;
using Models.Models.LookDirectionInput;
using Models.Models.MeleeAttack;
using Models.Models.MoveDirectionModel;
using Models.Models.PlayerBattle;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.ReplicatedLookDirection;
using Models.Models.RestoreHealth;
using Models.Models.Revival;
using Models.Models.RigidBodyEnabledModel;
using Models.Models.RobberInventoryCost;
using Models.Models.RoleTime;
using Models.Models.ShotArgs;
using Models.Models.ShotDebugInfoModel;
using Models.Models.ShotInterpolation;
using Models.Models.ShotResultModel;
using Models.Models.Skeleton;
using Models.Models.SkeletonAnimation;
using Models.Models.SubscribeEntities;
using Models.Models.Surrender;
using Models.Models.SurrenderCommand;
using Models.Models.ThrowItem;
using Models.Models.ThrowableItem;
using Models.Models.TransformModel;
using Models.Models.Turning;
using Models.Models.UsableItem;
using Models.Models.VectorInput;
using Models.Models.WaterConstraints;
using Models.Models.WeaponModel;
using Models.Models.WeaponReload;
using Models.Models.YawTowardsWorldObjects;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Grenade.BlindedEffect;
using Models.References.Replication;
using Models.References.Weapon;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.BattleCharacter
{
	public class BattleCharacterModel
	{
		[CompilerGenerated]
		private readonly BattleCharacterPrivateModel _003CPrivateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EventsModel _003CEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CGroundedEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CSwimmingStartEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CEnteredDeepWaterEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterData _003CData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterConfig _003CConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BodyIdModel _003CBodyIdModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITransformModel _003CTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterReplicatedTransformModel _003CReplicatedTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LastPositionModel _003CLastPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LookDirectionModel _003CLookDirection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReplicatedLookDirectionModel _003CReplicatedLookDirection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TurningModel _003CTurningModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LastLookDirectionModel _003CLastLookDirection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputsModel _003CInputsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CLastInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VectorInputModel _003CMoveInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LookDirectionInputModel _003CLookDirectionInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterVelocityModel _003CVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FireModel _003CFireModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CharacterControllerStateDescription> _003CCharacterControllerState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterControllerGroundModel _003CCharacterControllerGroundModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GroundConstraintsModel _003CGroundConstraintsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WaterConstraintsModel _003CWaterConstraintsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterControllerWaterModel _003CCharacterControllerWaterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsDead_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotArgsModel _003CShotArgsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly global::Models.Models.ShotResultModel.ShotResultModel _003CShotResultModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotInterpolationModel _003CShotInterpolationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DamageImmuneModel _003CDamageImmuneModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IMoveDirectionModel _003CMoveDirectionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IHitBoxAccessModel _003CHitBoxAccess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HitBoxIdModel _003CHitBoxId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkeletonAnimationModel _003CSkeletonAnimationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkeletonModel _003CSkeletonModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterAnimatorModel _003CAnimator_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsSprintingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IWeaponModel _003CWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponReloadModel _003CWeaponReload_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CrouchModel _003CCrouchModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly QuickSlotSelectProgressModel _003CQuickSlotSelectProgress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ItemInHandsModel _003CItemInHandsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterExitModel _003CExitModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpeedModel _003CCharacterSpeedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ItemActionProcessModel _003CItemActionProcess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ThrowItemModel _003CThrowItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventsSet<BattleCharacterContactEventData> _003CPhysicsContactEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UsableItemModel _003CUsableItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ThrowableItemModel _003CThrowableItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EnterLeaveVehicleRequestModel _003CEnterLeaveVehicleRequestModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CWeaponClickTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InVehicleModel _003CInVehicleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterCarInputModel _003CCarInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterHelicopterInputModel _003CHelicopterInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleCharacterStateModel _003CStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRigidBodyEnabledModel _003CRigidBodyEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleStanceModel _003CBattleStanceModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArmedModel _003CArmedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsBackgroundReload_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PlayerRoleDescription> _003CRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RestoreHealthModel _003CRestoreHealthModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChangeRoleTickIndexModel _003CChangeRoleTickIndexModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DeserterModel _003CDeserterModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DesiredYawModel _003CDesiredYawModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICustomizationModel _003CCustomizationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICustomizationVersionModel _003CCustomizationVersionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EntityAoiModel _003CAoiModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SurrenderCommandModel _003CSurrenderCommandModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArrestTargetModel _003CArrestTargetModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerBattleModel _003CPlayerBattleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BecomeRobberModel _003CBecomeRobberModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RobberInventoryCostModel _003CRobberInventoryCostModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CThreatenTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterLootNotificationModel _003CLootNotification_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IShotDebugInfoModel _003CShotDebugInfoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MeleeAttackModel _003CMeleeAttackModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CCenterPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KnockoutModel _003CKnockoutModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RevivalModel _003CRevivalModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SubscribeEntitiesModel _003CSubscribeEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RoleTimeModel _003CRoleTimeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IClientNotificationsCollection _003CClientNotifications_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakColliderModel _003CBreakColliderModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopCustomizeModel _003CCopCustomizeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KnockdownModel _003CKnockdownModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KnockdownLeaveStateModel _003CKnockdownLeaveStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionModel _003CEmotionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCargoModel _003CCargoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterValidationModel _003CValidationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<BlindedEffectDescription> _003CBlindedEffectModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly YawTowardsWorldObjectsModel _003CYawTowardsWorldObjectsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<WeaponSkinDescription> _003CCurrentWeaponSkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SurrenderStateModel _003CSurrenderStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICapsuleColliderParamsModel _003CCapsuleColliderParams_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterImmuneStateModel _003CImmuneStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsLeftShoulderView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasMovementIntention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BribeModel _003CBribeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ProlongedInteractionModel _003CProlongedInteractionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CTimeFalling_003Ek__BackingField;

		public BattleCharacterPrivateModel PrivateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateModel_003Ek__BackingField;
			}
		}

		public EventsModel Events
		{
			[CompilerGenerated]
			get
			{
				return _003CEvents_003Ek__BackingField;
			}
		}

		public IEventModel GroundedEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundedEvent_003Ek__BackingField;
			}
		}

		public IEventModel SwimmingStartEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingStartEvent_003Ek__BackingField;
			}
		}

		public IEventModel EnteredDeepWaterEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CEnteredDeepWaterEvent_003Ek__BackingField;
			}
		}

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public BattleCharacterData Data
		{
			[CompilerGenerated]
			get
			{
				return _003CData_003Ek__BackingField;
			}
		}

		public BattleCharacterConfig Config
		{
			[CompilerGenerated]
			get
			{
				return _003CConfig_003Ek__BackingField;
			}
		}

		public BodyIdModel BodyIdModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBodyIdModel_003Ek__BackingField;
			}
		}

		public PhysicsBodyId BodyId
		{
			get
			{
				return default(PhysicsBodyId);
			}
		}

		public ITransformModel Transform
		{
			[CompilerGenerated]
			get
			{
				return _003CTransform_003Ek__BackingField;
			}
		}

		public CharacterReplicatedTransformModel ReplicatedTransform
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicatedTransform_003Ek__BackingField;
			}
		}

		public LastPositionModel LastPositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLastPositionModel_003Ek__BackingField;
			}
		}

		public LookDirectionModel LookDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CLookDirection_003Ek__BackingField;
			}
		}

		public ReplicatedLookDirectionModel ReplicatedLookDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicatedLookDirection_003Ek__BackingField;
			}
		}

		public TurningModel TurningModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTurningModel_003Ek__BackingField;
			}
		}

		public LastLookDirectionModel LastLookDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CLastLookDirection_003Ek__BackingField;
			}
		}

		public InputsModel InputsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInputsModel_003Ek__BackingField;
			}
		}

		public InputModel Input
		{
			[CompilerGenerated]
			get
			{
				return _003CInput_003Ek__BackingField;
			}
		}

		public InputModel LastInput
		{
			[CompilerGenerated]
			get
			{
				return _003CLastInput_003Ek__BackingField;
			}
		}

		public VectorInputModel MoveInput
		{
			[CompilerGenerated]
			get
			{
				return _003CMoveInput_003Ek__BackingField;
			}
		}

		public LookDirectionInputModel LookDirectionInput
		{
			[CompilerGenerated]
			get
			{
				return _003CLookDirectionInput_003Ek__BackingField;
			}
		}

		public CharacterVelocityModel Velocity
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocity_003Ek__BackingField;
			}
		}

		public FireModel FireModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFireModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CharacterControllerStateDescription> CharacterControllerState
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControllerState_003Ek__BackingField;
			}
		}

		public CharacterControllerGroundModel CharacterControllerGroundModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControllerGroundModel_003Ek__BackingField;
			}
		}

		public GroundConstraintsModel GroundConstraintsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundConstraintsModel_003Ek__BackingField;
			}
		}

		public WaterConstraintsModel WaterConstraintsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterConstraintsModel_003Ek__BackingField;
			}
		}

		public CharacterControllerWaterModel CharacterControllerWaterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControllerWaterModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsDead
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDead_003Ek__BackingField;
			}
		}

		public ShotArgsModel ShotArgsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotArgsModel_003Ek__BackingField;
			}
		}

		public global::Models.Models.ShotResultModel.ShotResultModel ShotResultModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotResultModel_003Ek__BackingField;
			}
		}

		public ShotInterpolationModel ShotInterpolationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotInterpolationModel_003Ek__BackingField;
			}
		}

		public DamageImmuneModel DamageImmuneModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageImmuneModel_003Ek__BackingField;
			}
		}

		public IMoveDirectionModel MoveDirectionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMoveDirectionModel_003Ek__BackingField;
			}
		}

		public IHitBoxAccessModel HitBoxAccess
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBoxAccess_003Ek__BackingField;
			}
		}

		public HitBoxIdModel HitBoxId
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBoxId_003Ek__BackingField;
			}
		}

		public SkeletonAnimationModel SkeletonAnimationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSkeletonAnimationModel_003Ek__BackingField;
			}
		}

		public SkeletonModel SkeletonModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSkeletonModel_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorModel Animator
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimator_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsSprintingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSprintingModel_003Ek__BackingField;
			}
		}

		public IWeaponModel Weapon
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon_003Ek__BackingField;
			}
		}

		public WeaponReloadModel WeaponReload
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponReload_003Ek__BackingField;
			}
		}

		public CrouchModel CrouchModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchModel_003Ek__BackingField;
			}
		}

		public QuickSlotSelectProgressModel QuickSlotSelectProgress
		{
			[CompilerGenerated]
			get
			{
				return _003CQuickSlotSelectProgress_003Ek__BackingField;
			}
		}

		public ItemInHandsModel ItemInHandsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemInHandsModel_003Ek__BackingField;
			}
		}

		public CharacterExitModel ExitModel
		{
			[CompilerGenerated]
			get
			{
				return _003CExitModel_003Ek__BackingField;
			}
		}

		public CharacterSpeedModel CharacterSpeedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterSpeedModel_003Ek__BackingField;
			}
		}

		public ItemActionProcessModel ItemActionProcess
		{
			[CompilerGenerated]
			get
			{
				return _003CItemActionProcess_003Ek__BackingField;
			}
		}

		public ThrowItemModel ThrowItem
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowItem_003Ek__BackingField;
			}
		}

		public IEventsSet<BattleCharacterContactEventData> PhysicsContactEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsContactEvents_003Ek__BackingField;
			}
		}

		public UsableItemModel UsableItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUsableItemModel_003Ek__BackingField;
			}
		}

		public ThrowableItemModel ThrowableItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowableItemModel_003Ek__BackingField;
			}
		}

		public EnterLeaveVehicleRequestModel EnterLeaveVehicleRequestModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterLeaveVehicleRequestModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CHasArmor_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> WeaponClickTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponClickTickIndex_003Ek__BackingField;
			}
		}

		public InVehicleModel InVehicleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInVehicleModel_003Ek__BackingField;
			}
		}

		public BattleCharacterCarInputModel CarInput
		{
			[CompilerGenerated]
			get
			{
				return _003CCarInput_003Ek__BackingField;
			}
		}

		public BattleCharacterHelicopterInputModel HelicopterInput
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterInput_003Ek__BackingField;
			}
		}

		public IBattleCharacterStateModel StateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStateModel_003Ek__BackingField;
			}
		}

		public IRigidBodyEnabledModel RigidBodyEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CRigidBodyEnabled_003Ek__BackingField;
			}
		}

		public BattleStanceModel BattleStanceModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleStanceModel_003Ek__BackingField;
			}
		}

		public ArmedModel ArmedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CArmedModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsBackgroundReload
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBackgroundReload_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<PlayerRoleDescription> Role
		{
			[CompilerGenerated]
			get
			{
				return _003CRole_003Ek__BackingField;
			}
		}

		public RestoreHealthModel RestoreHealthModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRestoreHealthModel_003Ek__BackingField;
			}
		}

		public ChangeRoleTickIndexModel ChangeRoleTickIndexModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeRoleTickIndexModel_003Ek__BackingField;
			}
		}

		public DeserterModel DeserterModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDeserterModel_003Ek__BackingField;
			}
		}

		public DesiredYawModel DesiredYawModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDesiredYawModel_003Ek__BackingField;
			}
		}

		public ICustomizationModel CustomizationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationModel_003Ek__BackingField;
			}
		}

		public ICustomizationVersionModel CustomizationVersionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationVersionModel_003Ek__BackingField;
			}
		}

		public EntityAoiModel AoiModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAoiModel_003Ek__BackingField;
			}
		}

		public SurrenderCommandModel SurrenderCommandModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderCommandModel_003Ek__BackingField;
			}
		}

		public ArrestTargetModel ArrestTargetModel
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestTargetModel_003Ek__BackingField;
			}
		}

		public PlayerBattleModel PlayerBattleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerBattleModel_003Ek__BackingField;
			}
		}

		public BecomeRobberModel BecomeRobberModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberModel_003Ek__BackingField;
			}
		}

		public RobberInventoryCostModel RobberInventoryCostModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberInventoryCostModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> ThreatenTs
		{
			[CompilerGenerated]
			get
			{
				return _003CThreatenTs_003Ek__BackingField;
			}
		}

		public BattleCharacterLootNotificationModel LootNotification
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNotification_003Ek__BackingField;
			}
		}

		public IShotDebugInfoModel ShotDebugInfoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShotDebugInfoModel_003Ek__BackingField;
			}
		}

		public MeleeAttackModel MeleeAttackModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackModel_003Ek__BackingField;
			}
		}

		public IPositionModel CenterPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CCenterPosition_003Ek__BackingField;
			}
		}

		public KnockoutModel KnockoutModel
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutModel_003Ek__BackingField;
			}
		}

		public RevivalModel RevivalModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRevivalModel_003Ek__BackingField;
			}
		}

		public SubscribeEntitiesModel SubscribeEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CSubscribeEntities_003Ek__BackingField;
			}
		}

		public RoleTimeModel RoleTimeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRoleTimeModel_003Ek__BackingField;
			}
		}

		public IClientNotificationsCollection ClientNotifications
		{
			[CompilerGenerated]
			get
			{
				return _003CClientNotifications_003Ek__BackingField;
			}
		}

		public BreakColliderModel BreakColliderModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakColliderModel_003Ek__BackingField;
			}
		}

		public CopCustomizeModel CopCustomizeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCopCustomizeModel_003Ek__BackingField;
			}
		}

		public KnockdownModel KnockdownModel
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownModel_003Ek__BackingField;
			}
		}

		public KnockdownLeaveStateModel KnockdownLeaveStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownLeaveStateModel_003Ek__BackingField;
			}
		}

		public EmotionModel EmotionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionModel_003Ek__BackingField;
			}
		}

		public CharacterCargoModel CargoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoModel_003Ek__BackingField;
			}
		}

		public CharacterValidationModel ValidationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CValidationModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<BlindedEffectDescription> BlindedEffectModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlindedEffectModel_003Ek__BackingField;
			}
		}

		public YawTowardsWorldObjectsModel YawTowardsWorldObjectsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CYawTowardsWorldObjectsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<WeaponSkinDescription> CurrentWeaponSkin
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentWeaponSkin_003Ek__BackingField;
			}
		}

		public SurrenderStateModel SurrenderStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderStateModel_003Ek__BackingField;
			}
		}

		public ICapsuleColliderParamsModel CapsuleColliderParams
		{
			[CompilerGenerated]
			get
			{
				return _003CCapsuleColliderParams_003Ek__BackingField;
			}
		}

		public CharacterImmuneStateModel ImmuneStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CImmuneStateModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsLeftShoulderView
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLeftShoulderView_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasMovementIntention
		{
			[CompilerGenerated]
			get
			{
				return _003CHasMovementIntention_003Ek__BackingField;
			}
		}

		public BribeModel BribeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBribeModel_003Ek__BackingField;
			}
		}

		public ProlongedInteractionModel ProlongedInteractionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongedInteractionModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> TimeFalling
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeFalling_003Ek__BackingField;
			}
		}

		public BattleCharacterModel(int id, BattleCharacterConfig config, BattleCharacterData data, PlayerBattleModel playerBattleModel, IReplicationGridLayers replicationGridLayers)
		{
		}
	}
}
