using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.Armed;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacterHoldingCell;
using Models.Models.BattleStance;
using Models.Models.BecomeRobber;
using Models.Models.BreakeColliderModel;
using Models.Models.CharacterImmuneState;
using Models.Models.CharacterMainMenuExit;
using Models.Models.ContextMenuUseItem;
using Models.Models.Crouch;
using Models.Models.Emotion;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.Intention;
using Models.Models.Interact;
using Models.Models.InventoryUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.ItemInHands;
using Models.Models.Knockdown;
using Models.Models.LastQuickSlot;
using Models.Models.MeleeAttack;
using Models.Models.PrimitiveModel;
using Models.Models.ProlongedInteraction;
using Models.Models.ReloadParams;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.Sprint;
using Models.Models.Surrender;
using Models.Models.TakeInHandsIntentionOnEquipDelayEnds;
using Models.Models.VehicleLeave;
using Models.Models.WeaponReload;
using Models.Models.WorldInterruptModel;
using Models.References.Character;
using Models.References.Emotion;
using Models.References.Input;
using Models.References.Inventory;

namespace Models.Models.CharacterInterrupt
{
	public class CharacterInterruptModel
	{
		private readonly int _id;

		private readonly FireModel _fireModel;

		private readonly SprintModel _sprintModel;

		private readonly WeaponReloadModel _weaponReloadModel;

		private readonly IPrimitiveModel<bool> _targetAiming;

		private readonly AimingModel _aimingModel;

		private readonly AimStateModel _aimStateModel;

		private readonly CrouchModel _crouchModel;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly CharacterMainMenuExitModel _mainMenuExitModel;

		private readonly ReloadParamsModel _reloadParamsModel;

		private readonly IntentionModel _reloadIntention;

		private readonly IntentionModel _crouchIntention;

		private readonly ContextMenuUseItemModel _contextMenuUseItemModel;

		private readonly InventoryUseItemModel _inventoryUseItemModel;

		private readonly RequestModel<InventoryUseItemInputInfo> _inventoryUseItemRequest;

		private readonly RequestModel<ItemActionTypeDescription> _itemActionRequest;

		private readonly IEventModel _weaponReloadEvent;

		private readonly SurrenderModel _surrenderModel;

		private readonly BecomeRobberModel _becomeRobberModel;

		private readonly VehicleLeaveModel _vehicleLeaveModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		private readonly MeleeAttackModel _meleeAttackModel;

		private readonly BattleStanceModel _battleStanceModel;

		private readonly ArmedModel _armedModel;

		private readonly BreakColliderModel _breakColliderModel;

		private readonly KnockdownModel _knockdownModel;

		private readonly RequestModel<EmotionDescription> _emotionRequest;

		private readonly EmotionModel _emotionModel;

		private readonly RequestModel<CrouchInputDescription> _crouchRequest;

		private readonly IEventModel _shotInput;

		private readonly InteractModel _interactModel;

		private readonly RequestModel<QuickSlotDescription> _selectedQuickSlotRequest;

		private readonly ItemInHandsModel _itemInHandsModel;

		private readonly SelectedQuickSlotModel _selectedQuickSlotModel;

		private readonly LastQuickSlotModel _lastQuickSlotModel;

		private readonly CharacterImmuneStateModel _immuneStateModel;

		private readonly TakeInHandsIntentionOnEquipDelayEndsModel _takeInHandsIntentionOnEquipDelayEnds;

		private readonly BattleCharacterHoldingCellModel _holdingCellModel;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		public CharacterInterruptModel(int id, FireModel fireModel, SprintModel sprintModel, WeaponReloadModel weaponReloadModel, IPrimitiveModel<bool> targetAiming, AimingModel aimingModel, AimStateModel aimStateModel, CrouchModel crouchModel, ReloadParamsModel reloadParamsModel, IntentionModel reloadIntention, IntentionModel crouchIntention, ContextMenuUseItemModel contextMenuUseItemModel, InventoryUseItemModel inventoryUseItemModel, RequestModel<InventoryUseItemInputInfo> inventoryUseItemRequest, RequestModel<ItemActionTypeDescription> itemActionRequest, IEventModel weaponReloadEvent, SurrenderModel surrenderModel, BecomeRobberModel becomeRobberModel, VehicleLeaveModel vehicleLeaveModel, ArrestTargetModel arrestTargetModel, MeleeAttackModel meleeAttackModel, BattleStanceModel battleStanceModel, ArmedModel armedModel, BreakColliderModel breakColliderModel, KnockdownModel knockdownModel, RequestModel<EmotionDescription> emotionRequest, EmotionModel emotionModel, RequestModel<CrouchInputDescription> crouchRequest, IEventModel shotInput, InteractModel interactModel, RequestModel<QuickSlotDescription> selectedQuickSlotRequest, ItemInHandsModel itemInHandsModel, SelectedQuickSlotModel selectedQuickSlotModel, LastQuickSlotModel lastQuickSlotModel, ItemActionProcessModel itemActionProcessModel, CharacterMainMenuExitModel mainMenuExitModel, CharacterImmuneStateModel immuneStateModel, TakeInHandsIntentionOnEquipDelayEndsModel takeInHandsIntentionOnEquipDelayEnds, BattleCharacterHoldingCellModel holdingCellModel, ProlongedInteractionModel prolongedInteractionModel)
		{
		}

		public void InterruptWhen(CharacterInterruptionDependencyDescription interruptDescription, long now, IWorldInterruptModel worldInterruptModel)
		{
		}

		public void Interrupt(long now, IWorldInterruptModel worldInterruptModel)
		{
		}

		public void InterruptAndClear(long now, IWorldInterruptModel worldInterruptModel)
		{
		}

		public void StopReload(long now)
		{
		}

		public void StopCrouchSoft()
		{
		}

		public void StopCrouchHard()
		{
		}

		public void StopSurrender(long now)
		{
		}

		public void StopUseItem()
		{
		}

		private void ClearUseItem()
		{
		}

		public void StopThrowItem()
		{
		}

		public void ClearThrowItem()
		{
		}

		private void InterruptFire()
		{
		}

		private void InterruptFireCooldown()
		{
		}

		public void ClearSprint()
		{
		}

		private void StopSprint()
		{
		}

		public void InterruptAiming()
		{
		}

		public void InterruptUnlock()
		{
		}

		private void InterruptUseHideObject()
		{
		}

		private void InterruptTakeLootObject()
		{
		}

		private void InterruptTakeLootNode()
		{
		}

		private void InterruptBecomeRobber()
		{
		}

		private void ClearSurrender()
		{
		}

		public void InterruptVehicleLeave()
		{
		}

		public void StopSecurityAlarmCommand()
		{
		}

		private void StopBattleStance()
		{
		}

		public void StopArmedState()
		{
		}

		private void StopArrest(IWorldInterruptModel worldInterruptModel)
		{
		}

		private void StopInterruptArresting(IWorldInterruptModel worldInterruptModel)
		{
		}

		private void StopForceArrestTarget()
		{
		}

		private void StopArresting()
		{
		}

		private void StopRevivalCharacter(long now, IWorldInterruptModel worldInterruptModel)
		{
		}

		public void StopMeleeAttack()
		{
		}

		private void StopKnockdownState()
		{
		}

		public void StopRefillEquip(IWorldInterruptModel worldInterruptModel)
		{
		}

		public void StopEmotion()
		{
		}

		public void StopArrestLoot()
		{
		}

		public void StopTakeCargo()
		{
		}

		public void StopSetDrill()
		{
		}

		public void StopRemoveDrill()
		{
		}

		public void StopGetAccess()
		{
		}

		public void StopResetAccess()
		{
		}

		private void StopInteract()
		{
		}

		public void UnselectItemInHands()
		{
		}

		public void RememberAndUnselectItemInHands()
		{
		}

		private void ClearLastQuickSlot()
		{
		}

		public void StopTakeCash()
		{
		}

		public void StopRemovePoopPile()
		{
		}

		public void StopRepairBreach()
		{
		}

		public void StopMainMenuExit()
		{
		}

		public void StopChargeCumulativeItem()
		{
		}

		public void StopDefenseBlockInteraction()
		{
		}

		public void StopCloseSafeInteraction(IWorldInterruptModel worldInterruptModel)
		{
		}

		public void InterruptImmuneState(long now)
		{
		}

		public void RemoveImmuneState()
		{
		}

		public void StopUseFirstAidCabinet()
		{
		}

		private void UnsetTakeInHandsIntentionOnEquipDelay()
		{
		}

		public void StopCollectChargedCargoReward()
		{
		}

		public void StopEvict()
		{
		}

		public void StopRepairLaunderingCable()
		{
		}

		public void StopUsePointOfInterest()
		{
		}
	}
}
