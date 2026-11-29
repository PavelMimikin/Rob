using Framework.Core.Identified;
using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class CharacterInterruptionDependencyDescription : Identified
{
	public bool Fire { get; }

	public bool ClearSprint { get; }

	public bool StopSprint { get; }

	public bool Reload { get; }

	public bool Aiming { get; }

	public bool Crouch { get; }

	public bool Unlock { get; }

	public bool UseHideObject { get; }

	public bool TakeLootObject { get; }

	public bool TakeLootNode { get; }

	public bool TakeCash { get; }

	public bool RemovePoopPile { get; }

	public bool Arrest { get; }

	public bool VehicleLeave { get; }

	public bool RevivalCharacter { get; }

	public bool BecomeRobber { get; }

	public bool MeleeAttack { get; }

	public bool BattleStance { get; }

	public bool ArmedState { get; }

	public bool InterruptArresting { get; }

	public bool KnockdownState { get; }

	public bool RefillEquip { get; }

	public bool ArrestLoot { get; }

	public bool TakeCargo { get; }

	public bool SetDrill { get; }

	public bool GetAccess { get; }

	public bool ResetAccess { get; }

	public bool RemoveDrill { get; }

	public bool RepairBreach { get; }

	public bool UseFirstAidCabinet { get; }

	public bool Surrender { get; }

	public bool UseItem { get; }

	public bool ThrowItem { get; }

	public bool Emotion { get; }

	public bool MainMenuExit { get; }

	public bool ChargeCumulativeItem { get; }

	public bool DefenseBlockInteraction { get; }

	public bool CloseSafeInteraction { get; }

	public bool UnsetTakeInHandsIntention { get; }

	public bool CollectChargedCargoReward { get; }

	public bool Evict { get; }

	public bool RepairLaunderingCable { get; }

	public bool SecurityAlarmCommand { get; }

	public bool ImmuneState { get; }

	public bool FireCooldown { get; }

	public bool CrouchSoft { get; }

	public bool Interact { get; }

	public bool Arresting { get; }

	public bool LastQuickSlot { get; }

	public bool ClearUseItem { get; }

	public bool ClearThrowItem { get; }

	public bool RememberAndUnselectItemInHands { get; }

	public bool UsePointOfInterest { get; }

	public bool ForceArrest { get; }

	public CharacterInterruptionDependencyDescription(string id, bool fire, bool clearSprint, bool stopSprint, bool reload, bool aiming, bool crouch, bool unlock, bool useHideObject, bool takeLootObject, bool takeLootNode, bool takeCash, bool removePoopPile, bool arrest, bool vehicleLeave, bool revivalCharacter, bool becomeRobber, bool meleeAttack, bool battleStance, bool armedState, bool interruptArresting, bool knockdownState, bool refillEquip, bool arrestLoot, bool takeCargo, bool setDrill, bool getAccess, bool resetAccess, bool removeDrill, bool repairBreach, bool useFirstAidCabinet, bool surrender, bool useItem, bool throwItem, bool emotion, bool mainMenuExit, bool chargeCumulativeItem, bool defenseBlockInteraction, bool closeSafeInteraction, bool unsetTakeInHandsIntention, bool collectChargedCargoReward, bool evict, bool repairLaunderingCable, bool securityAlarmCommand, bool immuneState, bool fireCooldown, bool crouchSoft, bool interact, bool arresting, bool lastQuickSlot, bool clearUseItem, bool clearThrowItem, bool rememberAndUnselectItemInHands, bool usePointOfInterest, bool forceArrest)
		: base(null)
	{
	}
}
