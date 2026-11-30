using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References;
using Models.References.Battle;
using Models.References.Vehicle;

namespace Models.ReferencesProject.Descriptions.Battle
{
	public static class PlayerRoleDescriptions
	{
		private static readonly Enum<PlayerRoleDescription> _enum;

		[CompilerGenerated]
		private static readonly PlayerRoleDescription _003CSettler_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlayerRoleDescription _003CCitizen_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlayerRoleDescription _003CRobber_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlayerRoleDescription _003CCop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlayerRoleDescription _003CClanBattleMember_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlayerRoleDescription _003CPrisoner_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlayerRoleDescription _003CHubber_003Ek__BackingField;

		public static ReadOnlyEnum<PlayerRoleDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PlayerRoleDescription Settler
		{
			[CompilerGenerated]
			get
			{
				return _003CSettler_003Ek__BackingField;
			}
		}

		public static PlayerRoleDescription Citizen
		{
			[CompilerGenerated]
			get
			{
				return _003CCitizen_003Ek__BackingField;
			}
		}

		public static PlayerRoleDescription Robber
		{
			[CompilerGenerated]
			get
			{
				return _003CRobber_003Ek__BackingField;
			}
		}

		public static PlayerRoleDescription Cop
		{
			[CompilerGenerated]
			get
			{
				return _003CCop_003Ek__BackingField;
			}
		}

		public static PlayerRoleDescription ClanBattleMember
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleMember_003Ek__BackingField;
			}
		}

		public static PlayerRoleDescription Prisoner
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisoner_003Ek__BackingField;
			}
		}

		public static PlayerRoleDescription Hubber
		{
			[CompilerGenerated]
			get
			{
				return _003CHubber_003Ek__BackingField;
			}
		}

		private static PlayerRoleDescription New(string id, bool dropLootOnDeath, bool breakItemsOnDeath, bool diesOnLeave, bool diesOnBattleStopByPlayersCount, bool canTakeItemInHands, bool canDealDamage, bool canLootEntities, bool canUseTrader, bool canUnlock, bool ownedVehicleTrunkBreachAvailable, bool canArrestLoot, bool canRemoveDrill, float restoreHealthMax, long restoreHealthDelay, long restoreHealthPeriod, int restoreHealthAmount, bool canChangeInventory, bool canUseItemsInInventory, bool canVisibleSecurityAlarmMarkers, bool isMaskByCustomizationVisible, bool takesDamageThroughArmor, bool canUseHeal, bool canUseEquippedItemsFromInventory, bool nicknameSameRoleVisibleThroughWall, bool useLootBagSkin, bool canHackSecurityPanel, bool canRepairSecurityPanel, bool canScannedMetalDetector, bool isSurrenderCommandAvailable, bool canRespawn, bool needAutoRespawn, bool canSeeCopCarsWithPoliceRadio, bool canSeeKillLogsWithPoliceRadio, bool alwaysSeeKillLogs, bool canBreakColliders, bool canTakeCargo, bool useSpecialVehicle, VehicleGroupType specialVehicleGroupType, bool canExchangeCargo, bool canTakeCharacterLoot, bool canTakeVehicleLoot, bool removeVehicleOnDisconnect, bool spawnVehicleLootOnSuicide, long mainMenuExitDelay, IReadOnlyList<long> respawnCooldowns, long deathStreakTimerDuration, int killCumulativePoints, bool canChargeCumulativeItem, bool canOpenBankAccount, bool canSeeCopVehicleAlways, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDeathOrArrest, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDisconnect)
		{
			return null;
		}
	}
}
