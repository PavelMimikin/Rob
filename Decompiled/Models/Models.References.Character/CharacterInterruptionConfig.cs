using References.Attributes;

namespace Models.References.Character;

[BinarySerializable]
public class CharacterInterruptionConfig
{
	public CharacterInterruptionDependencyDescription Arrest { get; }

	public CharacterInterruptionDependencyDescription ArrestLoot { get; }

	public CharacterInterruptionDependencyDescription ChargeCumulativeItem { get; }

	public CharacterInterruptionDependencyDescription CheckHideObject { get; }

	public CharacterInterruptionDependencyDescription CloseSafe { get; }

	public CharacterInterruptionDependencyDescription CollectChargedCargoReward { get; }

	public CharacterInterruptionDependencyDescription EnterDeepWater { get; }

	public CharacterInterruptionDependencyDescription EnteringVehicle { get; }

	public CharacterInterruptionDependencyDescription Evict { get; }

	public CharacterInterruptionDependencyDescription GetAccess { get; }

	public CharacterInterruptionDependencyDescription HideInHideObject { get; }

	public CharacterInterruptionDependencyDescription InterruptArresting { get; }

	public CharacterInterruptionDependencyDescription Knockdown { get; }

	public CharacterInterruptionDependencyDescription Knockout { get; }

	public CharacterInterruptionDependencyDescription MeleeAttack { get; }

	public CharacterInterruptionDependencyDescription Reloading { get; }

	public CharacterInterruptionDependencyDescription RemoveDrill { get; }

	public CharacterInterruptionDependencyDescription RemovedFromVehicle { get; }

	public CharacterInterruptionDependencyDescription RepairLaunderingCable { get; }

	public CharacterInterruptionDependencyDescription ResetAccess { get; }

	public CharacterInterruptionDependencyDescription ReviveCharacter { get; }

	public CharacterInterruptionDependencyDescription SelectQuickSlot { get; }

	public CharacterInterruptionDependencyDescription SetDrill { get; }

	public CharacterInterruptionDependencyDescription Sprinting { get; }

	public CharacterInterruptionDependencyDescription BecomeRobber { get; }

	public CharacterInterruptionDependencyDescription StartEmotion { get; }

	public CharacterInterruptionDependencyDescription StartLootingNode { get; }

	public CharacterInterruptionDependencyDescription RaidDefenseBlockCommand { get; }

	public CharacterInterruptionDependencyDescription RefillEquip { get; }

	public CharacterInterruptionDependencyDescription RemovePoopPile { get; }

	public CharacterInterruptionDependencyDescription RepairBreach { get; }

	public CharacterInterruptionDependencyDescription RepairDefenseBlock { get; }

	public CharacterInterruptionDependencyDescription StartSwimming { get; }

	public CharacterInterruptionDependencyDescription StartTakeCash { get; }

	public CharacterInterruptionDependencyDescription StartThrowThrowableItem { get; }

	public CharacterInterruptionDependencyDescription StartUnlocking { get; }

	public CharacterInterruptionDependencyDescription UseFirstAidCabinet { get; }

	public CharacterInterruptionDependencyDescription Surrender { get; }

	public CharacterInterruptionDependencyDescription TakeCargo { get; }

	public CharacterInterruptionDependencyDescription TakeLootObjectProlonged { get; }

	public CharacterInterruptionDependencyDescription TakeLootObjectInstant { get; }

	public CharacterInterruptionDependencyDescription UseItemByContextMenu { get; }

	public CharacterInterruptionDependencyDescription UsePointOfInterest { get; }

	public CharacterInterruptionDependencyDescription UseUsableItem { get; }

	public CharacterInterruptionDependencyDescription SecurityAlarmInteraction { get; }

	public CharacterInterruptionDependencyDescription CrouchDisable { get; }

	public CharacterInterruptionDependencyDescription CrouchEnable { get; }

	public CharacterInterruptionDependencyDescription JumpStart { get; }

	public CharacterInterruptionDependencyDescription MoveInput { get; }

	public CharacterInterruptionDependencyDescription ShotFire { get; }

	public CharacterInterruptionDependencyDescription TargetAimingOff { get; }

	public CharacterInterruptionDependencyDescription TargetAimingOn { get; }

	public CharacterInterruptionDependencyDescription UseInventoryItem { get; }

	public CharacterInterruptionDependencyDescription WeaponClick { get; }

	public CharacterInterruptionDependencyDescription ReloadStart { get; }

	public CharacterInterruptionDependencyDescription OpenClose { get; }

	public CharacterInterruptionDependencyDescription StartLeaveVehicle { get; }

	public CharacterInterruptionDependencyDescription BreakCollider { get; }

	public CharacterInterruptionDependencyDescription ForceArrest { get; }

	public CharacterInterruptionConfig(CharacterInterruptionDependencyDescription arrest, CharacterInterruptionDependencyDescription arrestLoot, CharacterInterruptionDependencyDescription chargeCumulativeItem, CharacterInterruptionDependencyDescription checkHideObject, CharacterInterruptionDependencyDescription closeSafe, CharacterInterruptionDependencyDescription collectChargedCargoReward, CharacterInterruptionDependencyDescription enterDeepWater, CharacterInterruptionDependencyDescription enteringVehicle, CharacterInterruptionDependencyDescription evict, CharacterInterruptionDependencyDescription getAccess, CharacterInterruptionDependencyDescription hideInHideObject, CharacterInterruptionDependencyDescription interruptArresting, CharacterInterruptionDependencyDescription knockdown, CharacterInterruptionDependencyDescription knockout, CharacterInterruptionDependencyDescription meleeAttack, CharacterInterruptionDependencyDescription reloading, CharacterInterruptionDependencyDescription removeDrill, CharacterInterruptionDependencyDescription removedFromVehicle, CharacterInterruptionDependencyDescription repairLaunderingCable, CharacterInterruptionDependencyDescription resetAccess, CharacterInterruptionDependencyDescription reviveCharacter, CharacterInterruptionDependencyDescription selectQuickSlot, CharacterInterruptionDependencyDescription setDrill, CharacterInterruptionDependencyDescription sprinting, CharacterInterruptionDependencyDescription becomeRobber, CharacterInterruptionDependencyDescription startEmotion, CharacterInterruptionDependencyDescription startLootingNode, CharacterInterruptionDependencyDescription raidDefenseBlockCommand, CharacterInterruptionDependencyDescription refillEquip, CharacterInterruptionDependencyDescription removePoopPile, CharacterInterruptionDependencyDescription repairBreach, CharacterInterruptionDependencyDescription repairDefenseBlock, CharacterInterruptionDependencyDescription startSwimming, CharacterInterruptionDependencyDescription startTakeCash, CharacterInterruptionDependencyDescription startThrowThrowableItem, CharacterInterruptionDependencyDescription startUnlocking, CharacterInterruptionDependencyDescription useFirstAidCabinet, CharacterInterruptionDependencyDescription surrender, CharacterInterruptionDependencyDescription takeCargo, CharacterInterruptionDependencyDescription takeLootObjectProlonged, CharacterInterruptionDependencyDescription takeLootObjectInstant, CharacterInterruptionDependencyDescription useItemByContextMenu, CharacterInterruptionDependencyDescription usePointOfInterest, CharacterInterruptionDependencyDescription useUsableItem, CharacterInterruptionDependencyDescription securityAlarmInteraction, CharacterInterruptionDependencyDescription crouchDisable, CharacterInterruptionDependencyDescription crouchEnable, CharacterInterruptionDependencyDescription jumpStart, CharacterInterruptionDependencyDescription moveInput, CharacterInterruptionDependencyDescription shotFire, CharacterInterruptionDependencyDescription targetAimingOff, CharacterInterruptionDependencyDescription targetAimingOn, CharacterInterruptionDependencyDescription useInventoryItem, CharacterInterruptionDependencyDescription weaponClick, CharacterInterruptionDependencyDescription reloadStart, CharacterInterruptionDependencyDescription openClose, CharacterInterruptionDependencyDescription startLeaveVehicle, CharacterInterruptionDependencyDescription breakCollider, CharacterInterruptionDependencyDescription forceArrest)
	{
	}
}
