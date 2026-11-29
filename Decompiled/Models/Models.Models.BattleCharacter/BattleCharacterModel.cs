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

namespace Models.Models.BattleCharacter;

public class BattleCharacterModel
{
	public BattleCharacterPrivateModel PrivateModel { get; }

	public EventsModel Events { get; }

	public IEventModel GroundedEvent { get; }

	public IEventModel SwimmingStartEvent { get; }

	public IEventModel EnteredDeepWaterEvent { get; }

	public int Id { get; }

	public BattleCharacterData Data { get; }

	public BattleCharacterConfig Config { get; }

	public BodyIdModel BodyIdModel { get; }

	public PhysicsBodyId BodyId => default;

	public ITransformModel Transform { get; }

	public CharacterReplicatedTransformModel ReplicatedTransform { get; }

	public LastPositionModel LastPositionModel { get; }

	public LookDirectionModel LookDirection { get; }

	public ReplicatedLookDirectionModel ReplicatedLookDirection { get; }

	public TurningModel TurningModel { get; }

	public LastLookDirectionModel LastLookDirection { get; }

	public InputsModel InputsModel { get; }

	public InputModel Input { get; }

	public InputModel LastInput { get; }

	public VectorInputModel MoveInput { get; }

	public LookDirectionInputModel LookDirectionInput { get; }

	public CharacterVelocityModel Velocity { get; }

	public FireModel FireModel { get; }

	public IPrimitiveModel<CharacterControllerStateDescription> CharacterControllerState { get; }

	public CharacterControllerGroundModel CharacterControllerGroundModel { get; }

	public GroundConstraintsModel GroundConstraintsModel { get; }

	public WaterConstraintsModel WaterConstraintsModel { get; }

	public CharacterControllerWaterModel CharacterControllerWaterModel { get; }

	public IPrimitiveModel<bool> IsDead { get; }

	public ShotArgsModel ShotArgsModel { get; }

	public global::Models.Models.ShotResultModel.ShotResultModel ShotResultModel { get; }

	public ShotInterpolationModel ShotInterpolationModel { get; }

	public DamageImmuneModel DamageImmuneModel { get; }

	public IMoveDirectionModel MoveDirectionModel { get; }

	public IHitBoxAccessModel HitBoxAccess { get; }

	public HitBoxIdModel HitBoxId { get; }

	public SkeletonAnimationModel SkeletonAnimationModel { get; }

	public SkeletonModel SkeletonModel { get; }

	public BattleCharacterAnimatorModel Animator { get; }

	public IPrimitiveModel<bool> IsSprintingModel { get; }

	public IWeaponModel Weapon { get; }

	public WeaponReloadModel WeaponReload { get; }

	public CrouchModel CrouchModel { get; }

	public QuickSlotSelectProgressModel QuickSlotSelectProgress { get; }

	public ItemInHandsModel ItemInHandsModel { get; }

	public CharacterExitModel ExitModel { get; }

	public CharacterSpeedModel CharacterSpeedModel { get; }

	public ItemActionProcessModel ItemActionProcess { get; }

	public ThrowItemModel ThrowItem { get; }

	public IEventsSet<BattleCharacterContactEventData> PhysicsContactEvents { get; }

	public UsableItemModel UsableItemModel { get; }

	public ThrowableItemModel ThrowableItemModel { get; }

	public EnterLeaveVehicleRequestModel EnterLeaveVehicleRequestModel { get; }

	public IPrimitiveModel<bool> HasArmor { get; }

	public IPrimitiveModel<int> WeaponClickTickIndex { get; }

	public InVehicleModel InVehicleModel { get; }

	public BattleCharacterCarInputModel CarInput { get; }

	public BattleCharacterHelicopterInputModel HelicopterInput { get; }

	public IBattleCharacterStateModel StateModel { get; }

	public IRigidBodyEnabledModel RigidBodyEnabled { get; }

	public BattleStanceModel BattleStanceModel { get; }

	public ArmedModel ArmedModel { get; }

	public IPrimitiveModel<bool> IsBackgroundReload { get; }

	public IPrimitiveModel<PlayerRoleDescription> Role { get; }

	public RestoreHealthModel RestoreHealthModel { get; }

	public ChangeRoleTickIndexModel ChangeRoleTickIndexModel { get; }

	public DeserterModel DeserterModel { get; }

	public DesiredYawModel DesiredYawModel { get; }

	public ICustomizationModel CustomizationModel { get; }

	public ICustomizationVersionModel CustomizationVersionModel { get; }

	public EntityAoiModel AoiModel { get; }

	public SurrenderCommandModel SurrenderCommandModel { get; }

	public ArrestTargetModel ArrestTargetModel { get; }

	public PlayerBattleModel PlayerBattleModel { get; }

	public BecomeRobberModel BecomeRobberModel { get; }

	public RobberInventoryCostModel RobberInventoryCostModel { get; }

	public IPrimitiveModel<long> ThreatenTs { get; }

	public BattleCharacterLootNotificationModel LootNotification { get; }

	public IShotDebugInfoModel ShotDebugInfoModel { get; }

	public MeleeAttackModel MeleeAttackModel { get; }

	public IPositionModel CenterPosition { get; }

	public KnockoutModel KnockoutModel { get; }

	public RevivalModel RevivalModel { get; }

	public SubscribeEntitiesModel SubscribeEntities { get; }

	public RoleTimeModel RoleTimeModel { get; }

	public IClientNotificationsCollection ClientNotifications { get; }

	public BreakColliderModel BreakColliderModel { get; }

	public CopCustomizeModel CopCustomizeModel { get; }

	public KnockdownModel KnockdownModel { get; }

	public KnockdownLeaveStateModel KnockdownLeaveStateModel { get; }

	public EmotionModel EmotionModel { get; }

	public CharacterCargoModel CargoModel { get; }

	public CharacterValidationModel ValidationModel { get; }

	public IPrimitiveModel<BlindedEffectDescription> BlindedEffectModel { get; }

	public YawTowardsWorldObjectsModel YawTowardsWorldObjectsModel { get; }

	public IPrimitiveModel<WeaponSkinDescription> CurrentWeaponSkin { get; }

	public SurrenderStateModel SurrenderStateModel { get; }

	public ICapsuleColliderParamsModel CapsuleColliderParams { get; }

	public CharacterImmuneStateModel ImmuneStateModel { get; }

	public IPrimitiveModel<bool> IsLeftShoulderView { get; }

	public IPrimitiveModel<bool> HasMovementIntention { get; }

	public BribeModel BribeModel { get; }

	public ProlongedInteractionModel ProlongedInteractionModel { get; }

	public IPrimitiveModel<long> TimeFalling { get; }

	public BattleCharacterModel(int id, BattleCharacterConfig config, BattleCharacterData data, PlayerBattleModel playerBattleModel, IReplicationGridLayers replicationGridLayers)
	{
	}
}
