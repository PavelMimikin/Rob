using System;
using System.Numerics;
using System.Runtime.CompilerServices;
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

namespace Models.Models.BattleCharacterPrivate
{
	public class BattleCharacterPrivateModel
	{
		[CompilerGenerated]
		private readonly IEventModel _003CShotInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CShotEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CDamagedEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CWeaponReloadEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CJumpInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CSelectNotEmptyQuickSlotEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CLeaveEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CLeaveHideObjectEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CSurrenderCommandEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CFinishArrestEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CBecomeRobberEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CWarpedEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CMeleeAttackEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CForceKnockoutEndEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CDropCargoEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CSuicideEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CKnockedOutByFallDamage_003Ek__BackingField;

		[TupleElementNames(new string[] { null, null, null, "isFree" })]
		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<OutbuildingSlotDescription, FirstAidCabinetSlotDescription, CopPresetDescription, bool>> _003CRespawnRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<InventoryUseItemInputInfo> _003CInventoryUseItemRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<Vector3, Vector3>> _003CTeleportRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<SprintInputDescription> _003CSprintRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<CrouchInputDescription> _003CCrouchRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<QuickSlotDescription> _003CSelectQuickSlotRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<ItemActionTypeDescription> _003CItemActionRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<UseEntityCommandDescription, int>> _003CUseEntityRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<PlayerRoleDescription> _003CRemoveRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<LocationHideObjectDescription> _003CTeleportIntoHideObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<Unit> _003CTeleportOutOfHideObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<SurrenderInputDescription> _003CSurrenderRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<int> _003CInteractRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<Vector3> _003CKnockdownRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<FallDamageTrackRequestDescription> _003CFallDamageTrackRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<float> _003CFallDamageRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<GrenadeDescription, Vector3, Vector3>> _003CThrowGrenadeRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<int> _003CPutCargoInInventoryRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<AimModeDescription> _003CAimModeRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<LeftShoulderViewInputDescription> _003CLeftShoulderViewRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<EmotionDescription> _003CEmotionRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<CargoProductionWorkbenchInputDescription, int>> _003CCargoProductionWorkbenchInputRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int>> _003CProlongedInteractionRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEquipSlotsModel _003CEquipSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEquipAmmoModel _003CEquipAmmo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InitArmorModel _003CInitArmorModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPocketsModel _003CPockets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArmorModel _003CArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipSlotsDelaysModel _003CEquipSlotsDelays_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TakeInHandsIntentionOnEquipDelayEndsModel _003CTakeInHandsIntentionOnEquipDelayEnds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SelectedQuickSlotModel _003CSelectedQuickSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponMagazineModel _003CMagazine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ContextMenuUseItemModel _003CContextMenuUseItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly QuickSlotsModel _003CQuickSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HealthModel _003CHealth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReloadParamsModel _003CReloadParamsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterInterruptModel _003CInterruptModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CIndexRollback_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DamageModel _003CDamageModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SprintModel _003CSprintModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IntentionModel _003CReloadIntention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CTargetAiming_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AimingModel _003CAiming_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AimStateModel _003CAimStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<AimModeDescription> _003CAimModeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HitsModel _003CHitsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CNonLethalHitTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RandomModel _003CRandom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponSpreadArgsModel _003CWeaponSpreadArgsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<float> _003CWeaponSpread_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IntentionModel _003CCrouchIntention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CCheatSprintEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CCheatReduceIncomeDamageToOneEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CMovementInertiaDisabledByCheat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CCheatReduceIncomeDetentionPointsToOneEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleLeaveModel _003CVehicleLeave_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryUseItemModel _003CInventoryUseItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopInfoModel _003CCopInfoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterHideObjectStateModel _003CHideObjectStateModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SurrenderModel _003CSurrenderModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CTeleportTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractModel _003CInteractModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LastQuickSlotModel _003CLastQuickSlotModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FallDamageTrackModel _003CFallDamageTrack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UsableItemCooldownModel _003CUsableItemCooldownModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ThrowableItemCooldownModel _003CThrowableItemCooldownModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimeEffectsModel _003CTimeEffectsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlindedStateModel _003CBlindedState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterMainMenuExitModel _003CMainMenuExitModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoveSpeedModel _003CMoveSpeedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterCameraModel _003CCameraModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterControllerModel _003CCharacterController_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PlayerLeaveBattleReasonDescription> _003CPlayerLeaveBattleReasonModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterStaminaModel _003CStamina_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterStaminaDamageModel _003CStaminaDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityDamageModel _003CVelocityDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DetentionPointsModel _003CDetentionPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterDamageZoneModel _003CDamageZone_003Ek__BackingField;

		public IEventModel ShotInput
		{
			[CompilerGenerated]
			get
			{
				return _003CShotInput_003Ek__BackingField;
			}
		}

		public IEventModel ShotEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CShotEvent_003Ek__BackingField;
			}
		}

		public IEventModel DamagedEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CDamagedEvent_003Ek__BackingField;
			}
		}

		public IEventModel WeaponReloadEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponReloadEvent_003Ek__BackingField;
			}
		}

		public IEventModel JumpInput
		{
			[CompilerGenerated]
			get
			{
				return _003CJumpInput_003Ek__BackingField;
			}
		}

		public IEventModel SelectNotEmptyQuickSlotEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectNotEmptyQuickSlotEvent_003Ek__BackingField;
			}
		}

		public IEventModel LeaveEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveEvent_003Ek__BackingField;
			}
		}

		public IEventModel LeaveHideObjectEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveHideObjectEvent_003Ek__BackingField;
			}
		}

		public IEventModel SurrenderCommandEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderCommandEvent_003Ek__BackingField;
			}
		}

		public IEventModel FinishArrestEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CFinishArrestEvent_003Ek__BackingField;
			}
		}

		public IEventModel BecomeRobberEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberEvent_003Ek__BackingField;
			}
		}

		public IEventModel WarpedEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CWarpedEvent_003Ek__BackingField;
			}
		}

		public IEventModel MeleeAttackEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackEvent_003Ek__BackingField;
			}
		}

		public IEventModel ForceKnockoutEndEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CForceKnockoutEndEvent_003Ek__BackingField;
			}
		}

		public IEventModel DropCargoEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CDropCargoEvent_003Ek__BackingField;
			}
		}

		public IEventModel SuicideEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CSuicideEvent_003Ek__BackingField;
			}
		}

		public IEventModel KnockedOutByFallDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockedOutByFallDamage_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { null, null, null, "isFree" })]
		public RequestModel<ValueTuple<OutbuildingSlotDescription, FirstAidCabinetSlotDescription, CopPresetDescription, bool>> RespawnRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnRequest_003Ek__BackingField;
			}
		}

		public RequestModel<InventoryUseItemInputInfo> InventoryUseItemRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemRequest_003Ek__BackingField;
			}
		}

		public RequestModel<ValueTuple<Vector3, Vector3>> TeleportRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleportRequest_003Ek__BackingField;
			}
		}

		public RequestModel<SprintInputDescription> SprintRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintRequest_003Ek__BackingField;
			}
		}

		public RequestModel<CrouchInputDescription> CrouchRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchRequest_003Ek__BackingField;
			}
		}

		public RequestModel<QuickSlotDescription> SelectQuickSlotRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectQuickSlotRequest_003Ek__BackingField;
			}
		}

		public RequestModel<ItemActionTypeDescription> ItemActionRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CItemActionRequest_003Ek__BackingField;
			}
		}

		public RequestModel<ValueTuple<UseEntityCommandDescription, int>> UseEntityRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CUseEntityRequest_003Ek__BackingField;
			}
		}

		public RequestModel<PlayerRoleDescription> RemoveRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveRequest_003Ek__BackingField;
			}
		}

		public RequestModel<LocationHideObjectDescription> TeleportIntoHideObject
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleportIntoHideObject_003Ek__BackingField;
			}
		}

		public RequestModel<Unit> TeleportOutOfHideObject
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleportOutOfHideObject_003Ek__BackingField;
			}
		}

		public RequestModel<SurrenderInputDescription> SurrenderRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderRequest_003Ek__BackingField;
			}
		}

		public RequestModel<int> InteractRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractRequest_003Ek__BackingField;
			}
		}

		public RequestModel<Vector3> KnockdownRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownRequest_003Ek__BackingField;
			}
		}

		public RequestModel<FallDamageTrackRequestDescription> FallDamageTrackRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamageTrackRequest_003Ek__BackingField;
			}
		}

		public RequestModel<float> FallDamageRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamageRequest_003Ek__BackingField;
			}
		}

		public RequestModel<ValueTuple<GrenadeDescription, Vector3, Vector3>> ThrowGrenadeRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowGrenadeRequest_003Ek__BackingField;
			}
		}

		public RequestModel<int> PutCargoInInventoryRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargoInInventoryRequest_003Ek__BackingField;
			}
		}

		public RequestModel<AimModeDescription> AimModeRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CAimModeRequest_003Ek__BackingField;
			}
		}

		public RequestModel<LeftShoulderViewInputDescription> LeftShoulderViewRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CLeftShoulderViewRequest_003Ek__BackingField;
			}
		}

		public RequestModel<EmotionDescription> EmotionRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionRequest_003Ek__BackingField;
			}
		}

		public RequestModel<ValueTuple<CargoProductionWorkbenchInputDescription, int>> CargoProductionWorkbenchInputRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchInputRequest_003Ek__BackingField;
			}
		}

		public RequestModel<ValueTuple<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, int>> ProlongedInteractionRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CProlongedInteractionRequest_003Ek__BackingField;
			}
		}

		public IInventoryModel Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public IEquipSlotsModel EquipSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipSlots_003Ek__BackingField;
			}
		}

		public IEquipAmmoModel EquipAmmo
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipAmmo_003Ek__BackingField;
			}
		}

		public InitArmorModel InitArmorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitArmorModel_003Ek__BackingField;
			}
		}

		public IPocketsModel Pockets
		{
			[CompilerGenerated]
			get
			{
				return _003CPockets_003Ek__BackingField;
			}
		}

		public ArmorModel Armor
		{
			[CompilerGenerated]
			get
			{
				return _003CArmor_003Ek__BackingField;
			}
		}

		public EquipSlotsDelaysModel EquipSlotsDelays
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipSlotsDelays_003Ek__BackingField;
			}
		}

		public TakeInHandsIntentionOnEquipDelayEndsModel TakeInHandsIntentionOnEquipDelayEnds
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeInHandsIntentionOnEquipDelayEnds_003Ek__BackingField;
			}
		}

		public SelectedQuickSlotModel SelectedQuickSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedQuickSlot_003Ek__BackingField;
			}
		}

		public WeaponMagazineModel Magazine
		{
			[CompilerGenerated]
			get
			{
				return _003CMagazine_003Ek__BackingField;
			}
		}

		public ContextMenuUseItemModel ContextMenuUseItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CContextMenuUseItemModel_003Ek__BackingField;
			}
		}

		public QuickSlotsModel QuickSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CQuickSlots_003Ek__BackingField;
			}
		}

		public HealthModel Health
		{
			[CompilerGenerated]
			get
			{
				return _003CHealth_003Ek__BackingField;
			}
		}

		public ReloadParamsModel ReloadParamsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadParamsModel_003Ek__BackingField;
			}
		}

		public CharacterInterruptModel InterruptModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> IndexRollback
		{
			[CompilerGenerated]
			get
			{
				return _003CIndexRollback_003Ek__BackingField;
			}
		}

		public DamageModel DamageModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageModel_003Ek__BackingField;
			}
		}

		public SprintModel SprintModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSprintModel_003Ek__BackingField;
			}
		}

		public IntentionModel ReloadIntention
		{
			[CompilerGenerated]
			get
			{
				return _003CReloadIntention_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> TargetAiming
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetAiming_003Ek__BackingField;
			}
		}

		public AimingModel Aiming
		{
			[CompilerGenerated]
			get
			{
				return _003CAiming_003Ek__BackingField;
			}
		}

		public AimStateModel AimStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAimStateModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<AimModeDescription> AimModeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAimModeModel_003Ek__BackingField;
			}
		}

		public HitsModel HitsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHitsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> NonLethalHitTs
		{
			[CompilerGenerated]
			get
			{
				return _003CNonLethalHitTs_003Ek__BackingField;
			}
		}

		public RandomModel Random
		{
			[CompilerGenerated]
			get
			{
				return _003CRandom_003Ek__BackingField;
			}
		}

		public WeaponSpreadArgsModel WeaponSpreadArgsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSpreadArgsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<float> WeaponSpread
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSpread_003Ek__BackingField;
			}
		}

		public IntentionModel CrouchIntention
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouchIntention_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> CheatSprintEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatSprintEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> CheatReduceIncomeDamageToOneEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatReduceIncomeDamageToOneEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> MovementInertiaDisabledByCheat
		{
			[CompilerGenerated]
			get
			{
				return _003CMovementInertiaDisabledByCheat_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> CheatReduceIncomeDetentionPointsToOneEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CCheatReduceIncomeDetentionPointsToOneEnabled_003Ek__BackingField;
			}
		}

		public VehicleLeaveModel VehicleLeave
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleLeave_003Ek__BackingField;
			}
		}

		public InventoryUseItemModel InventoryUseItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryUseItemModel_003Ek__BackingField;
			}
		}

		public CopInfoModel CopInfoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCopInfoModel_003Ek__BackingField;
			}
		}

		public CharacterHideObjectStateModel HideObjectStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjectStateModel_003Ek__BackingField;
			}
		}

		public SurrenderModel SurrenderModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> TeleportTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleportTs_003Ek__BackingField;
			}
		}

		public InteractModel InteractModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractModel_003Ek__BackingField;
			}
		}

		public LastQuickSlotModel LastQuickSlotModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLastQuickSlotModel_003Ek__BackingField;
			}
		}

		public FallDamageTrackModel FallDamageTrack
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamageTrack_003Ek__BackingField;
			}
		}

		public UsableItemCooldownModel UsableItemCooldownModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUsableItemCooldownModel_003Ek__BackingField;
			}
		}

		public ThrowableItemCooldownModel ThrowableItemCooldownModel
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowableItemCooldownModel_003Ek__BackingField;
			}
		}

		public ITimeEffectsModel TimeEffectsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeEffectsModel_003Ek__BackingField;
			}
		}

		public BlindedStateModel BlindedState
		{
			[CompilerGenerated]
			get
			{
				return _003CBlindedState_003Ek__BackingField;
			}
		}

		public CharacterMainMenuExitModel MainMenuExitModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMainMenuExitModel_003Ek__BackingField;
			}
		}

		public MoveSpeedModel MoveSpeedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMoveSpeedModel_003Ek__BackingField;
			}
		}

		public BattleCharacterCameraModel CameraModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraModel_003Ek__BackingField;
			}
		}

		public CharacterControllerModel CharacterController
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterController_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<PlayerLeaveBattleReasonDescription> PlayerLeaveBattleReasonModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerLeaveBattleReasonModel_003Ek__BackingField;
			}
		}

		public BattleCharacterStaminaModel Stamina
		{
			[CompilerGenerated]
			get
			{
				return _003CStamina_003Ek__BackingField;
			}
		}

		public BattleCharacterStaminaDamageModel StaminaDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CStaminaDamage_003Ek__BackingField;
			}
		}

		public VelocityDamageModel VelocityDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocityDamage_003Ek__BackingField;
			}
		}

		public DetentionPointsModel DetentionPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionPoints_003Ek__BackingField;
			}
		}

		public BattleCharacterDamageZoneModel DamageZone
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZone_003Ek__BackingField;
			}
		}

		public BattleCharacterPrivateModel(int id, BattleCharacterConfig config, BattleCharacterData data, IWeaponModel weaponModel, IPrimitiveModel<bool> isDead, IPrimitiveModel<bool> isBackgroundReload, IPrimitiveModel<bool> isSprintingModel, IPrimitiveModel<BlindedEffectDescription> blindedEffectModel, CharacterSpeedModel characterSpeedModel, IMoveDirectionModel moveDirectionModel, CrouchModel crouchModel, BodyIdModel bodyIdModel, ICapsuleColliderParamsModel capsuleColliderParams, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, CharacterControllerGroundModel characterControllerGroundModel, CharacterControllerWaterModel characterControllerWaterModel, GroundConstraintsModel groundConstraintsModel, WaterConstraintsModel waterConstraintsModel, FireModel fireModel, WeaponReloadModel weaponReloadModel, BecomeRobberModel becomeRobberModel, ArrestTargetModel arrestTargetModel, MeleeAttackModel meleeAttackModel, BattleStanceModel battleStanceModel, BreakColliderModel breakColliderModel, KnockdownModel knockdownModel, ArmedModel armedModel, EmotionModel emotionModel, ItemInHandsModel itemInHandsModel, ItemActionProcessModel itemActionProcessModel, CharacterHideObjectStateModel hideObjectStateModel, SurrenderStateModel surrenderStateModel, EventsModel events, CharacterImmuneStateModel immuneStateModel, IPrimitiveModel<bool> isLeftShoulderView, BattleCharacterHoldingCellModel holdingCellModel, ProlongedInteractionModel prolongedInteractionModel)
		{
		}
	}
}
