using System;
using System.Collections.Generic;
using Models.References.Vehicle;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Battle;

[BinarySerializable]
public class PlayerRoleDescription : MyEnumItem
{
	[Obsolete("Create/Use flags")]
	public bool IsCop => false;

	[Obsolete("Create/Use flags")]
	public bool IsCitizen => false;

	[Obsolete("Create/Use flags")]
	public bool IsPrisoner => false;

	[Obsolete("Create/Use flags")]
	public bool IsRobber => false;

	[Obsolete("Create/Use flags")]
	public bool IsSettler => false;

	[Obsolete("Create/Use flags")]
	public bool IsClanBattleMember => false;

	[Obsolete("Create/Use flags")]
	public bool IsHubber => false;

	[Obsolete("Create/Use flags")]
	public bool IsCivilian => false;

	public bool DropLootOnDeath { get; }

	public bool BreakItemsOnDeath { get; }

	public bool DiesOnLeave { get; }

	public bool DiesOnBattleStopByPlayersCount { get; }

	public bool CanTakeItemInHands { get; }

	public bool CanDealDamage { get; }

	public bool CanLootEntities { get; }

	public bool CanTakeCharacterLoot { get; }

	public bool CanTakeVehicleLoot { get; }

	public bool CanUseTrader { get; }

	public bool CanBreakColliders { get; }

	public bool NeedHideCurrency => false;

	public bool HasCopSalary => false;

	public bool CanUnlock { get; }

	public bool CanGetAccess => false;

	public bool CanResetAccess => false;

	public bool OwnedVehicleTrunkBreachAvailable { get; }

	public bool CanBecomeCop => false;

	public bool CanBecomeCitizen => false;

	public bool HasCopPaid => false;

	public bool UseSpecialVehicle { get; }

	public VehicleGroupType SpecialVehicleGroupType { get; }

	public bool CanBecomeRobber => false;

	public bool HasWantedPoints => false;

	public bool HasAuthority => false;

	public bool CanArrestLoot { get; }

	public float RestoreHealthMax { get; }

	public long RestoreHealthDelay { get; }

	public long RestoreHealthPeriod { get; }

	public int RestoreHealthAmount { get; }

	public bool CanChangeInventory { get; }

	public bool CanUseItemsInInventory { get; }

	public bool CanVisibleSecurityAlarmMarkers { get; }

	public bool TakesDamageThroughArmor { get; }

	public bool CanUseHeal { get; }

	public bool CanUseEquippedItemsFromInventory { get; }

	public bool CanRespawn { get; }

	public bool NeedAutoRespawn { get; }

	public bool UseCopRespawnPoints => false;

	public bool CanRefillCopAmmo => false;

	public bool NicknameSameRoleVisibleThroughWall { get; }

	public bool UseLootBagSkin { get; }

	public bool CanHackSecurityPanel { get; }

	public bool CanRepairSecurityPanel { get; }

	public bool CanScannedMetalDetector { get; }

	public bool CanSurrender => false;

	public bool CanArrest => false;

	public bool CanForceArrest => false;

	public bool CanInterruptArresting => false;

	public bool CanBeArrested => false;

	public bool IsSurrenderCommandAvailable { get; }

	public bool CanSeeCopVehicleAlways { get; }

	public bool CanSeeCopCarsWithPoliceRadio { get; }

	public bool CanSeeKillLogsWithPoliceRadio { get; }

	public bool AlwaysSeeKillLogs { get; }

	public bool CanHitSurrendered => false;

	public bool CanHitCamera => false;

	public bool CanHitNpc => false;

	public bool CanChangeCopPreset => false;

	public bool CanTakeCargo { get; }

	public bool CanExchangeCargo { get; }

	public bool CanRemoveDrill { get; }

	public bool IsBagVisible => false;

	public bool IsMaskVisible => false;

	public bool IsMaskByCustomizationVisible { get; }

	public bool CanUseBollard => false;

	public bool RemoveVehicleOnDisconnect { get; }

	public bool SpawnVehicleLootOnSuicide { get; }

	public bool SpawnVehicleLootOnTeleport => false;

	public bool CanJoinClanBattle => false;

	public long MainMenuExitDelay { get; }

	public IReadOnlyList<long> RespawnCooldowns { get; }

	public long DeathStreakTimerDuration { get; }

	public int KillCumulativePoints { get; }

	public bool CanBeKnockedOut => false;

	public bool CanUseMap => false;

	public bool CanChargeCumulativeItem { get; }

	public bool IsBlockingBuildingReset => false;

	public bool HasDetentionPoints => false;

	public bool CanRentCar => false;

	public bool CanInteractWithBuyer => false;

	public bool CanLoseEverythingWhenResettingLayer => false;

	public bool CanShoot => false;

	public bool CanMeleeAttack => false;

	public bool CanAim => false;

	public bool CanReloadInHands => false;

	public bool CanReloadInInventory => false;

	public bool CanUseItemsInHands => false;

	public bool CanThrow => false;

	public bool CanUseCopRewardBox => false;

	public bool CanShowArmor => false;

	public bool IsOutsideLaw => false;

	public bool CanUseSirenBuff => false;

	public bool CanEquipCopPreset => false;

	public bool CanUnlockVendorTreeNodes => false;

	public bool CanWithdrawCash => false;

	public bool CanOpenBankAccount { get; }

	public bool CanUseConsumableItem => false;

	public bool CanUsePersonalRepository => false;

	public bool CanUsePoliceBadgeRepository => false;

	public bool CanExchangeCurrency => false;

	public bool CanClaimInventoryItems => false;

	public bool CanOfferBribe => false;

	public bool CanAcceptBribe => false;

	public bool CanTakeBattlePassPointsForKill => false;

	public bool CanTriggerSoundUponLeavingACashZone => false;

	public IReadOnlyList<UserTargetBattleDescription> TargetBattlesAfterDeathOrArrest { get; }

	public IReadOnlyList<UserTargetBattleDescription> TargetBattlesAfterDisconnect { get; }

	public PlayerRoleDescription(string id, int index, bool dropLootOnDeath, bool breakItemsOnDeath, bool diesOnLeave, bool diesOnBattleStopByPlayersCount, bool canTakeItemInHands, bool canDealDamage, bool canLootEntities, bool canUseTrader, bool canUnlock, bool ownedVehicleTrunkBreachAvailable, bool canArrestLoot, bool canRemoveDrill, float restoreHealthMax, long restoreHealthDelay, long restoreHealthPeriod, int restoreHealthAmount, bool canChangeInventory, bool canUseItemsInInventory, bool canVisibleSecurityAlarmMarkers, bool isMaskByCustomizationVisible, bool takesDamageThroughArmor, bool canUseHeal, bool canUseEquippedItemsFromInventory, bool nicknameSameRoleVisibleThroughWall, bool useLootBagSkin, bool canHackSecurityPanel, bool canRepairSecurityPanel, bool canScannedMetalDetector, bool isSurrenderCommandAvailable, bool canRespawn, bool needAutoRespawn, bool canSeeCopCarsWithPoliceRadio, bool canSeeKillLogsWithPoliceRadio, bool alwaysSeeKillLogs, bool canBreakColliders, bool canTakeCargo, bool useSpecialVehicle, VehicleGroupType specialVehicleGroupType, bool canExchangeCargo, bool canTakeCharacterLoot, bool canTakeVehicleLoot, bool removeVehicleOnDisconnect, bool spawnVehicleLootOnSuicide, long mainMenuExitDelay, IReadOnlyList<long> respawnCooldowns, long deathStreakTimerDuration, int killCumulativePoints, bool canChargeCumulativeItem, bool canOpenBankAccount, bool canSeeCopVehicleAlways, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDeathOrArrest, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDisconnect)
		: base(null, 0)
	{
	}
}
