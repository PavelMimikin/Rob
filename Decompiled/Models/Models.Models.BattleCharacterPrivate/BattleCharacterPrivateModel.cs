using System.Numerics;
using Framework.Core.Unit;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.Armed;
using Models.Models.Armor;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacterCamera;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.BattleCharacterHoldingCell;
using Models.Models.BattleCharacterStamina;
using Models.Models.BattleCharacterStaminaDamage;
using Models.Models.BattleStance;
using Models.Models.BecomeRobber;
using Models.Models.BlindedState;
using Models.Models.BodyId;
using Models.Models.BreakeColliderModel;
using Models.Models.CapsuleColliderParamsModel;
using Models.Models.CharacterController;
using Models.Models.CharacterControllerGround;
using Models.Models.CharacterControllerWater;
using Models.Models.CharacterHideObjectState;
using Models.Models.CharacterImmuneState;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterMainMenuExit;
using Models.Models.CharacterSpeed;
using Models.Models.ContextMenuUseItem;
using Models.Models.CopInfo;
using Models.Models.Crouch;
using Models.Models.Damage;
using Models.Models.DetentionPoints;
using Models.Models.Emotion;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.EventModel;
using Models.Models.Events;
using Models.Models.FallDamageTrack;
using Models.Models.Fire;
using Models.Models.GroundConstraints;
using Models.Models.Health;
using Models.Models.Hits;
using Models.Models.InitArmor;
using Models.Models.Intention;
using Models.Models.Interact;
using Models.Models.InventoryModel;
using Models.Models.InventoryUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.ItemInHands;
using Models.Models.Knockdown;
using Models.Models.LastQuickSlot;
using Models.Models.MeleeAttack;
using Models.Models.MoveDirectionModel;
using Models.Models.MoveSpeed;
using Models.Models.PocketsModel;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.Models.QuickSlots;
using Models.Models.Random;
using Models.Models.ReloadParams;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.Sprint;
using Models.Models.Surrender;
using Models.Models.TakeInHandsIntentionOnEquipDelayEnds;
using Models.Models.ThrowableItemCooldown;
using Models.Models.TimeEffectsModel;
using Models.Models.UsableItemCooldown;
using Models.Models.VehicleLeave;
using Models.Models.VelocityDamage;
using Models.Models.WaterConstraints;
using Models.Models.WeaponMagazine;
using Models.Models.WeaponModel;
using Models.Models.WeaponReload;
using Models.Models.WeaponSpreadArgs;
using Models.References;
using Models.References.Battle;
using Models.References.Builder;
using Models.References.Character;
using Models.References.Character.FallDamage;
using Models.References.Cop;
using Models.References.Emotion;
using Models.References.FirstAidCabinet;
using Models.References.Grenade;
using Models.References.Grenade.BlindedEffect;
using Models.References.HideObject;
using Models.References.Input;
using Models.References.Inventory;
using Models.References.Surrender;

namespace Models.Models.BattleCharacterPrivate;

public class BattleCharacterPrivateModel
{
	public IEventModel ShotInput { get; }

	public IEventModel ShotEvent { get; }

	public IEventModel DamagedEvent { get; }

	public IEventModel WeaponReloadEvent { get; }

	public IEventModel JumpInput { get; }

	public IEventModel SelectNotEmptyQuickSlotEvent { get; }

	public IEventModel LeaveEvent { get; }

	public IEventModel LeaveHideObjectEvent { get; }

	public IEventModel SurrenderCommandEvent { get; }

	public IEventModel FinishArrestEvent { get; }

	public IEventModel BecomeRobberEvent { get; }

	public IEventModel WarpedEvent { get; }

	public IEventModel MeleeAttackEvent { get; }

	public IEventModel ForceKnockoutEndEvent { get; }

	public IEventModel DropCargoEvent { get; }

	public IEventModel SuicideEvent { get; }

	public IEventModel KnockedOutByFallDamage { get; }

	public RequestModel<(OutbuildingSlotDescription, FirstAidCabinetSlotDescription, CopPresetDescription, bool isFree)> RespawnRequest { get; }

	public RequestModel<InventoryUseItemInputInfo> InventoryUseItemRequest { get; }

	public RequestModel<(Vector3, Vector3)> TeleportRequest { get; }

	public RequestModel<SprintInputDescription> SprintRequest { get; }

	public RequestModel<CrouchInputDescription> CrouchRequest { get; }

	public RequestModel<QuickSlotDescription> SelectQuickSlotRequest { get; }

	public RequestModel<ItemActionTypeDescription> ItemActionRequest { get; }

	public RequestModel<(UseEntityCommandDescription, int)> UseEntityRequest { get; }

	public RequestModel<PlayerRoleDescription> RemoveRequest { get; }

	public RequestModel<LocationHideObjectDescription> TeleportIntoHideObject { get; }

	public RequestModel<Unit> TeleportOutOfHideObject { get; }

	public RequestModel<SurrenderInputDescription> SurrenderRequest { get; }

	public RequestModel<int> InteractRequest { get; }

	public RequestModel<Vector3> KnockdownRequest { get; }

	public RequestModel<FallDamageTrackRequestDescription> FallDamageTrackRequest { get; }

	public RequestModel<float> FallDamageRequest { get; }

	public RequestModel<(GrenadeDescription, Vector3, Vector3)> ThrowGrenadeRequest { get; }

	public RequestModel<int> PutCargoInInventoryRequest { get; }

	public RequestModel<AimModeDescription> AimModeRequest { get; }

	public RequestModel<LeftShoulderViewInputDescription> LeftShoulderViewRequest { get; }

	public RequestModel<EmotionDescription> EmotionRequest { get; }

	public RequestModel<(CargoProductionWorkbenchInputDescription, int)> CargoProductionWorkbenchInputRequest { get; }

	public RequestModel<(ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int)> ProlongedInteractionRequest { get; }

	public IInventoryModel Inventory { get; }

	public IEquipSlotsModel EquipSlots { get; }

	public IEquipAmmoModel EquipAmmo { get; }

	public InitArmorModel InitArmorModel { get; }

	public IPocketsModel Pockets { get; }

	public ArmorModel Armor { get; }

	public EquipSlotsDelaysModel EquipSlotsDelays { get; }

	public TakeInHandsIntentionOnEquipDelayEndsModel TakeInHandsIntentionOnEquipDelayEnds { get; }

	public SelectedQuickSlotModel SelectedQuickSlot { get; }

	public WeaponMagazineModel Magazine { get; }

	public ContextMenuUseItemModel ContextMenuUseItemModel { get; }

	public QuickSlotsModel QuickSlots { get; }

	public HealthModel Health { get; }

	public ReloadParamsModel ReloadParamsModel { get; }

	public CharacterInterruptModel InterruptModel { get; }

	public IPrimitiveModel<long> IndexRollback { get; }

	public DamageModel DamageModel { get; }

	public SprintModel SprintModel { get; }

	public IntentionModel ReloadIntention { get; }

	public IPrimitiveModel<bool> TargetAiming { get; }

	public AimingModel Aiming { get; }

	public AimStateModel AimStateModel { get; }

	public IPrimitiveModel<AimModeDescription> AimModeModel { get; }

	public HitsModel HitsModel { get; }

	public IPrimitiveData<long> NonLethalHitTs { get; }

	public RandomModel Random { get; }

	public WeaponSpreadArgsModel WeaponSpreadArgsModel { get; }

	public IPrimitiveModel<float> WeaponSpread { get; }

	public IntentionModel CrouchIntention { get; }

	public IPrimitiveModel<bool> CheatSprintEnabled { get; }

	public IPrimitiveModel<bool> CheatReduceIncomeDamageToOneEnabled { get; }

	public IPrimitiveModel<bool> MovementInertiaDisabledByCheat { get; }

	public IPrimitiveModel<bool> CheatReduceIncomeDetentionPointsToOneEnabled { get; }

	public VehicleLeaveModel VehicleLeave { get; }

	public InventoryUseItemModel InventoryUseItemModel { get; }

	public CopInfoModel CopInfoModel { get; }

	public CharacterHideObjectStateModel HideObjectStateModel { get; }

	public SurrenderModel SurrenderModel { get; }

	public IPrimitiveModel<long> TeleportTs { get; }

	public InteractModel InteractModel { get; }

	public LastQuickSlotModel LastQuickSlotModel { get; }

	public FallDamageTrackModel FallDamageTrack { get; }

	public UsableItemCooldownModel UsableItemCooldownModel { get; }

	public ThrowableItemCooldownModel ThrowableItemCooldownModel { get; }

	public ITimeEffectsModel TimeEffectsModel { get; }

	public BlindedStateModel BlindedState { get; }

	public CharacterMainMenuExitModel MainMenuExitModel { get; }

	public MoveSpeedModel MoveSpeedModel { get; }

	public BattleCharacterCameraModel CameraModel { get; }

	public CharacterControllerModel CharacterController { get; }

	public IPrimitiveModel<PlayerLeaveBattleReasonDescription> PlayerLeaveBattleReasonModel { get; }

	public BattleCharacterStaminaModel Stamina { get; }

	public BattleCharacterStaminaDamageModel StaminaDamage { get; }

	public VelocityDamageModel VelocityDamage { get; }

	public DetentionPointsModel DetentionPoints { get; }

	public BattleCharacterDamageZoneModel DamageZone { get; }

	public BattleCharacterPrivateModel(int id, BattleCharacterConfig config, BattleCharacterData data, IWeaponModel weaponModel, IPrimitiveModel<bool> isDead, IPrimitiveModel<bool> isBackgroundReload, IPrimitiveModel<bool> isSprintingModel, IPrimitiveModel<BlindedEffectDescription> blindedEffectModel, CharacterSpeedModel characterSpeedModel, IMoveDirectionModel moveDirectionModel, CrouchModel crouchModel, BodyIdModel bodyIdModel, ICapsuleColliderParamsModel capsuleColliderParams, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, CharacterControllerGroundModel characterControllerGroundModel, CharacterControllerWaterModel characterControllerWaterModel, GroundConstraintsModel groundConstraintsModel, WaterConstraintsModel waterConstraintsModel, FireModel fireModel, WeaponReloadModel weaponReloadModel, BecomeRobberModel becomeRobberModel, ArrestTargetModel arrestTargetModel, MeleeAttackModel meleeAttackModel, BattleStanceModel battleStanceModel, BreakColliderModel breakColliderModel, KnockdownModel knockdownModel, ArmedModel armedModel, EmotionModel emotionModel, ItemInHandsModel itemInHandsModel, ItemActionProcessModel itemActionProcessModel, CharacterHideObjectStateModel hideObjectStateModel, SurrenderStateModel surrenderStateModel, EventsModel events, CharacterImmuneStateModel immuneStateModel, IPrimitiveModel<bool> isLeftShoulderView, BattleCharacterHoldingCellModel holdingCellModel, ProlongedInteractionModel prolongedInteractionModel)
	{
	}
}
