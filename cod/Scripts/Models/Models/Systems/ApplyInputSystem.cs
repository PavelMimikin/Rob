using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.AmmoModel;
using Models.Models.Armor;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacterCarInput;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.BattleCharacterHelicopterInput;
using Models.Models.BattleCharacterHoldingCell;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BecomeRobber;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterCargo;
using Models.Models.CharacterController;
using Models.Models.CharacterInterrupt;
using Models.Models.CharacterValidation;
using Models.Models.ContextMenuUseItem;
using Models.Models.Crouch;
using Models.Models.CrouchStandUp;
using Models.Models.DropCargoModel;
using Models.Models.Emotion;
using Models.Models.EmotionSlots;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.Health;
using Models.Models.InVehicle;
using Models.Models.Input;
using Models.Models.Intention;
using Models.Models.Interact;
using Models.Models.InventoryModel;
using Models.Models.InventoryUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.Knockout;
using Models.Models.LookDirectionInput;
using Models.Models.MeleeAttack;
using Models.Models.PocketsModel;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.QuickSlots;
using Models.Models.ReloadParams;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.ShotInterpolation;
using Models.Models.Sprint;
using Models.Models.Surrender;
using Models.Models.SurrenderCommand;
using Models.Models.ThrowItem;
using Models.Models.ThrowableItem;
using Models.Models.ThrowableItemCooldown;
using Models.Models.UsableItem;
using Models.Models.UsableItemCooldown;
using Models.Models.VectorInput;
using Models.Models.WeaponMagazine;
using Models.Models.WeaponModel;
using Models.Models.WeaponReload;
using Models.Models.WorldInterruptModel;
using Models.Models.WorldModel.VehiclesWorld;
using Models.References;
using Models.References.Battle;
using Models.References.Emotion;
using Models.References.Input;
using Models.References.Inventory;
using Models.References.Surrender;
using Models.References.Weapon;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "input", "healthModel", "moveInput", "lookDirectionInput", "shotInput", "fireModel", "indexRollbackModel", "interpolationModel", "sprintRequest",
		"sprintModel", "weaponMagazine", "weaponReloadEvent", "weaponReload", "aiming", "aimStateModel", "targetAiming", "reloadIntention", "characterController", "crouchModel",
		"crouchIntention", "crouchRequest", "quickSlots", "selectedQuickSlot", "quickSlotSelectProgress", "selectQuickSlotRequest", "weapon", "jumpInput", "useEntityRequestModel", "inventory",
		"armorModel", "usableItemModel", "equipAmmoModel", "weaponClickTickIndex", "stateModel", "battleCharacterCarInputModel", "battleCharacterHelicopterInputModel", "pocketsModel", "contextMenuUseItemModel", "inventoryUseItemRequest",
		"inventoryUseItemModel", "equipSlots", "reloadParamsModel", "roleModel", "characterInterruptModel", "publicRole", "surrenderModel", "surrenderRequest", "surrenderCommandEvent", "surrenderCommandModel",
		"arrestTargetModel", "becomeRobberEvent", "becomeRobberModel", "meleeAttackEvent", "meleeAttackModel", "interactRequest", "interactModel", "knockoutModel", "breakColliderModel", "cargoModel",
		"dropCargoEvent", "emotionRequest", "inVehicleModel", "validationModel", "usableItemCooldownModel", "throwableItemModel", "throwItem", "throwableItemCooldownModel", "itemActionProcess", "itemActionRequest",
		"emotionSlotsModel", "aimModeRequest", "leftShoulderViewRequest", "equipSlotsDelays", "holdingCell", "prolongedInteractionModel", "battleCharacterDamageZone", "emotionModel", null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null
	})]
	public class ApplyInputSystem : System<ValueTuple<int, InputModel, HealthModel, VectorInputModel, LookDirectionInputModel, IEventModel, FireModel, ValueTuple<IPrimitiveModel<long>, ShotInterpolationModel, RequestModel<SprintInputDescription>, SprintModel, WeaponMagazineModel, IEventModel, WeaponReloadModel, ValueTuple<AimingModel, AimStateModel, IPrimitiveModel<bool>, IntentionModel, CharacterControllerModel, CrouchModel, IntentionModel, ValueTuple<RequestModel<CrouchInputDescription>, QuickSlotsModel, SelectedQuickSlotModel, QuickSlotSelectProgressModel, RequestModel<QuickSlotDescription>, IWeaponModel, IEventModel, ValueTuple<RequestModel<ValueTuple<UseEntityCommandDescription, int>>, IInventoryModel, ArmorModel, UsableItemModel, IEquipAmmoModel, IPrimitiveModel<int>, IBattleCharacterStateModel, ValueTuple<BattleCharacterCarInputModel, BattleCharacterHelicopterInputModel, IPocketsModel, ContextMenuUseItemModel, RequestModel<InventoryUseItemInputInfo>, InventoryUseItemModel, IEquipSlotsModel, ValueTuple<ReloadParamsModel, IPrimitiveModel<PlayerRoleDescription>, CharacterInterruptModel, IPrimitiveModel<PlayerRoleDescription>, SurrenderModel, RequestModel<SurrenderInputDescription>, IEventModel, ValueTuple<SurrenderCommandModel, ArrestTargetModel, IEventModel, BecomeRobberModel, IEventModel, MeleeAttackModel, RequestModel<int>, ValueTuple<InteractModel, KnockoutModel, BreakColliderModel, CharacterCargoModel, IEventModel, RequestModel<EmotionDescription>, InVehicleModel, ValueTuple<CharacterValidationModel, UsableItemCooldownModel, ThrowableItemModel, ThrowItemModel, ThrowableItemCooldownModel, ItemActionProcessModel, RequestModel<ItemActionTypeDescription>, ValueTuple<EmotionSlotsModel, RequestModel<AimModeDescription>, RequestModel<LeftShoulderViewInputDescription>, EquipSlotsDelaysModel, BattleCharacterHoldingCellModel, ProlongedInteractionModel, BattleCharacterDamageZoneModel, ValueTuple<EmotionModel>>>>>>>>>>>>>
	{
		private readonly int _snapshotsHistorySize;

		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly BattleModeDescription _battleMode;

		private readonly IDropCargoModel _dropCargoModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly VehiclesWorldModel _vehicles;

		public ApplyInputSystem(int snapshotsHistorySize, IWorldInterruptModel worldInterruptModel, BattleModeDescription battleMode, IDropCargoModel dropCargoModel, CrouchStandUpModel crouchStandUpModel, VehiclesWorldModel vehicles)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void InteractInput(bool isInteractInput, int entityId, InteractModel interactModel, RequestModel<int> interactRequest, CharacterInterruptModel characterInterruptModel, CharacterValidationModel validationModel)
		{
		}

		private void EmotionInput(EmotionSlotDescription emotionSlot, RequestModel<EmotionDescription> emotionRequest, BecomeRobberModel becomeRobber, ArrestTargetModel arrestTarget, CharacterCargoModel cargoModel, int id, CrouchModel crouchModel, CharacterControllerModel characterControllerModel, MeleeAttackModel meleeAttackModel, CharacterValidationModel validationModel, ItemActionProcessModel itemActionProcess, EmotionSlotsModel emotionSlotsModel)
		{
		}

		private bool TryGetEmotion(EmotionSlotsModel emotionSlotsModel, EmotionSlotDescription slot, out EmotionDescription emotion)
		{
			emotion = null;
			return false;
		}

		private bool CheckUseItemOnMove(UsableItemDescription usableItem, VectorInputModel inputModel, CharacterControllerModel characterController)
		{
			return false;
		}

		private bool StandUpCheck(int id, CrouchModel crouchModel, CharacterControllerModel characterControllerModel)
		{
			return false;
		}

		private void StopFire(FireModel fireModel, IEventModel shotInput)
		{
		}

		private bool TryGetOtherWeapon(QuickSlotDescription currentWeaponSlot, QuickSlotsModel quickSlots, IEquipAmmoModel equipAmmoModel, out QuickSlotDescription otherWeaponSlot, out WeaponDescription otherWeaponSlotWeapon, out IAmmoModel otherWeaponAmmoModel)
		{
			otherWeaponSlot = null;
			otherWeaponSlotWeapon = null;
			otherWeaponAmmoModel = null;
			return false;
		}

		private void StopSprint(SprintModel sprintModel)
		{
		}

		private void StopUnavailableWhileMovingItemUse(ContextMenuUseItemModel contextMenuUseItemModel, SelectedQuickSlotModel selectedQuickSlot, IInventoryModel inventoryModel, IPocketsModel pockets, ItemActionProcessModel itemActionProcess, CharacterInterruptModel characterInterruptModel)
		{
		}
	}
}
