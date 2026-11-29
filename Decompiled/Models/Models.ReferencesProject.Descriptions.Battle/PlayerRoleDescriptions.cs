using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References;
using Models.References.Battle;
using Models.References.Vehicle;

namespace Models.ReferencesProject.Descriptions.Battle;

public static class PlayerRoleDescriptions
{
	private static readonly Enum<PlayerRoleDescription> _enum;

	public static ReadOnlyEnum<PlayerRoleDescription> Enum => null;

	public static PlayerRoleDescription Settler { get; }

	public static PlayerRoleDescription Citizen { get; }

	public static PlayerRoleDescription Robber { get; }

	public static PlayerRoleDescription Cop { get; }

	public static PlayerRoleDescription ClanBattleMember { get; }

	public static PlayerRoleDescription Prisoner { get; }

	public static PlayerRoleDescription Hubber { get; }

	private static PlayerRoleDescription New(string id, bool dropLootOnDeath, bool breakItemsOnDeath, bool diesOnLeave, bool diesOnBattleStopByPlayersCount, bool canTakeItemInHands, bool canDealDamage, bool canLootEntities, bool canUseTrader, bool canUnlock, bool ownedVehicleTrunkBreachAvailable, bool canArrestLoot, bool canRemoveDrill, float restoreHealthMax, long restoreHealthDelay, long restoreHealthPeriod, int restoreHealthAmount, bool canChangeInventory, bool canUseItemsInInventory, bool canVisibleSecurityAlarmMarkers, bool isMaskByCustomizationVisible, bool takesDamageThroughArmor, bool canUseHeal, bool canUseEquippedItemsFromInventory, bool nicknameSameRoleVisibleThroughWall, bool useLootBagSkin, bool canHackSecurityPanel, bool canRepairSecurityPanel, bool canScannedMetalDetector, bool isSurrenderCommandAvailable, bool canRespawn, bool needAutoRespawn, bool canSeeCopCarsWithPoliceRadio, bool canSeeKillLogsWithPoliceRadio, bool alwaysSeeKillLogs, bool canBreakColliders, bool canTakeCargo, bool useSpecialVehicle, VehicleGroupType specialVehicleGroupType, bool canExchangeCargo, bool canTakeCharacterLoot, bool canTakeVehicleLoot, bool removeVehicleOnDisconnect, bool spawnVehicleLootOnSuicide, long mainMenuExitDelay, IReadOnlyList<long> respawnCooldowns, long deathStreakTimerDuration, int killCumulativePoints, bool canChargeCumulativeItem, bool canOpenBankAccount, bool canSeeCopVehicleAlways, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDeathOrArrest, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDisconnect)
	{
		return null;
	}
}
