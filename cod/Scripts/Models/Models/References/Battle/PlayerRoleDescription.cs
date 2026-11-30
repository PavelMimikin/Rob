using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Vehicle;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Battle
{
	[BinarySerializable]
	public class PlayerRoleDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CDropLootOnDeath_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CBreakItemsOnDeath_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CDiesOnLeave_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CDiesOnBattleStopByPlayersCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanTakeItemInHands_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanDealDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanLootEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanTakeCharacterLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanTakeVehicleLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanUseTrader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanBreakColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanUnlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003COwnedVehicleTrunkBreachAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CUseSpecialVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleGroupType _003CSpecialVehicleGroupType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanArrestLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRestoreHealthMax_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRestoreHealthDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRestoreHealthPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRestoreHealthAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanChangeInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanUseItemsInInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanVisibleSecurityAlarmMarkers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CTakesDamageThroughArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanUseHeal_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanUseEquippedItemsFromInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanRespawn_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNeedAutoRespawn_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNicknameSameRoleVisibleThroughWall_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CUseLootBagSkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanHackSecurityPanel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanRepairSecurityPanel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanScannedMetalDetector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsSurrenderCommandAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanSeeCopVehicleAlways_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanSeeCopCarsWithPoliceRadio_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanSeeKillLogsWithPoliceRadio_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CAlwaysSeeKillLogs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanTakeCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanExchangeCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanRemoveDrill_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsMaskByCustomizationVisible_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CRemoveVehicleOnDisconnect_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CSpawnVehicleLootOnSuicide_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CMainMenuExitDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<long> _003CRespawnCooldowns_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDeathStreakTimerDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CKillCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanChargeCumulativeItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanOpenBankAccount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<UserTargetBattleDescription> _003CTargetBattlesAfterDeathOrArrest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<UserTargetBattleDescription> _003CTargetBattlesAfterDisconnect_003Ek__BackingField;

		[Obsolete("Create/Use flags")]
		public bool IsCop
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Create/Use flags")]
		public bool IsCitizen
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Create/Use flags")]
		public bool IsPrisoner
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Create/Use flags")]
		public bool IsRobber
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Create/Use flags")]
		public bool IsSettler
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Create/Use flags")]
		public bool IsClanBattleMember
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Create/Use flags")]
		public bool IsHubber
		{
			get
			{
				return false;
			}
		}

		[Obsolete("Create/Use flags")]
		public bool IsCivilian
		{
			get
			{
				return false;
			}
		}

		public bool DropLootOnDeath
		{
			[CompilerGenerated]
			get
			{
				return _003CDropLootOnDeath_003Ek__BackingField;
			}
		}

		public bool BreakItemsOnDeath
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakItemsOnDeath_003Ek__BackingField;
			}
		}

		public bool DiesOnLeave
		{
			[CompilerGenerated]
			get
			{
				return _003CDiesOnLeave_003Ek__BackingField;
			}
		}

		public bool DiesOnBattleStopByPlayersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CDiesOnBattleStopByPlayersCount_003Ek__BackingField;
			}
		}

		public bool CanTakeItemInHands
		{
			[CompilerGenerated]
			get
			{
				return _003CCanTakeItemInHands_003Ek__BackingField;
			}
		}

		public bool CanDealDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CCanDealDamage_003Ek__BackingField;
			}
		}

		public bool CanLootEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CCanLootEntities_003Ek__BackingField;
			}
		}

		public bool CanTakeCharacterLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CCanTakeCharacterLoot_003Ek__BackingField;
			}
		}

		public bool CanTakeVehicleLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CCanTakeVehicleLoot_003Ek__BackingField;
			}
		}

		public bool CanUseTrader
		{
			[CompilerGenerated]
			get
			{
				return _003CCanUseTrader_003Ek__BackingField;
			}
		}

		public bool CanBreakColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CCanBreakColliders_003Ek__BackingField;
			}
		}

		public bool NeedHideCurrency
		{
			get
			{
				return false;
			}
		}

		public bool HasCopSalary
		{
			get
			{
				return false;
			}
		}

		public bool CanUnlock
		{
			[CompilerGenerated]
			get
			{
				return _003CCanUnlock_003Ek__BackingField;
			}
		}

		public bool CanGetAccess
		{
			get
			{
				return false;
			}
		}

		public bool CanResetAccess
		{
			get
			{
				return false;
			}
		}

		public bool OwnedVehicleTrunkBreachAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedVehicleTrunkBreachAvailable_003Ek__BackingField;
			}
		}

		public bool CanBecomeCop
		{
			get
			{
				return false;
			}
		}

		public bool CanBecomeCitizen
		{
			get
			{
				return false;
			}
		}

		public bool HasCopPaid
		{
			get
			{
				return false;
			}
		}

		public bool UseSpecialVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CUseSpecialVehicle_003Ek__BackingField;
			}
		}

		public VehicleGroupType SpecialVehicleGroupType
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecialVehicleGroupType_003Ek__BackingField;
			}
		}

		public bool CanBecomeRobber
		{
			get
			{
				return false;
			}
		}

		public bool HasWantedPoints
		{
			get
			{
				return false;
			}
		}

		public bool HasAuthority
		{
			get
			{
				return false;
			}
		}

		public bool CanArrestLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CCanArrestLoot_003Ek__BackingField;
			}
		}

		public float RestoreHealthMax
		{
			[CompilerGenerated]
			get
			{
				return _003CRestoreHealthMax_003Ek__BackingField;
			}
		}

		public long RestoreHealthDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CRestoreHealthDelay_003Ek__BackingField;
			}
		}

		public long RestoreHealthPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CRestoreHealthPeriod_003Ek__BackingField;
			}
		}

		public int RestoreHealthAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CRestoreHealthAmount_003Ek__BackingField;
			}
		}

		public bool CanChangeInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CCanChangeInventory_003Ek__BackingField;
			}
		}

		public bool CanUseItemsInInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CCanUseItemsInInventory_003Ek__BackingField;
			}
		}

		public bool CanVisibleSecurityAlarmMarkers
		{
			[CompilerGenerated]
			get
			{
				return _003CCanVisibleSecurityAlarmMarkers_003Ek__BackingField;
			}
		}

		public bool TakesDamageThroughArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CTakesDamageThroughArmor_003Ek__BackingField;
			}
		}

		public bool CanUseHeal
		{
			[CompilerGenerated]
			get
			{
				return _003CCanUseHeal_003Ek__BackingField;
			}
		}

		public bool CanUseEquippedItemsFromInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CCanUseEquippedItemsFromInventory_003Ek__BackingField;
			}
		}

		public bool CanRespawn
		{
			[CompilerGenerated]
			get
			{
				return _003CCanRespawn_003Ek__BackingField;
			}
		}

		public bool NeedAutoRespawn
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedAutoRespawn_003Ek__BackingField;
			}
		}

		public bool UseCopRespawnPoints
		{
			get
			{
				return false;
			}
		}

		public bool CanRefillCopAmmo
		{
			get
			{
				return false;
			}
		}

		public bool NicknameSameRoleVisibleThroughWall
		{
			[CompilerGenerated]
			get
			{
				return _003CNicknameSameRoleVisibleThroughWall_003Ek__BackingField;
			}
		}

		public bool UseLootBagSkin
		{
			[CompilerGenerated]
			get
			{
				return _003CUseLootBagSkin_003Ek__BackingField;
			}
		}

		public bool CanHackSecurityPanel
		{
			[CompilerGenerated]
			get
			{
				return _003CCanHackSecurityPanel_003Ek__BackingField;
			}
		}

		public bool CanRepairSecurityPanel
		{
			[CompilerGenerated]
			get
			{
				return _003CCanRepairSecurityPanel_003Ek__BackingField;
			}
		}

		public bool CanScannedMetalDetector
		{
			[CompilerGenerated]
			get
			{
				return _003CCanScannedMetalDetector_003Ek__BackingField;
			}
		}

		public bool CanSurrender
		{
			get
			{
				return false;
			}
		}

		public bool CanArrest
		{
			get
			{
				return false;
			}
		}

		public bool CanForceArrest
		{
			get
			{
				return false;
			}
		}

		public bool CanInterruptArresting
		{
			get
			{
				return false;
			}
		}

		public bool CanBeArrested
		{
			get
			{
				return false;
			}
		}

		public bool IsSurrenderCommandAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSurrenderCommandAvailable_003Ek__BackingField;
			}
		}

		public bool CanSeeCopVehicleAlways
		{
			[CompilerGenerated]
			get
			{
				return _003CCanSeeCopVehicleAlways_003Ek__BackingField;
			}
		}

		public bool CanSeeCopCarsWithPoliceRadio
		{
			[CompilerGenerated]
			get
			{
				return _003CCanSeeCopCarsWithPoliceRadio_003Ek__BackingField;
			}
		}

		public bool CanSeeKillLogsWithPoliceRadio
		{
			[CompilerGenerated]
			get
			{
				return _003CCanSeeKillLogsWithPoliceRadio_003Ek__BackingField;
			}
		}

		public bool AlwaysSeeKillLogs
		{
			[CompilerGenerated]
			get
			{
				return _003CAlwaysSeeKillLogs_003Ek__BackingField;
			}
		}

		public bool CanHitSurrendered
		{
			get
			{
				return false;
			}
		}

		public bool CanHitCamera
		{
			get
			{
				return false;
			}
		}

		public bool CanHitNpc
		{
			get
			{
				return false;
			}
		}

		public bool CanChangeCopPreset
		{
			get
			{
				return false;
			}
		}

		public bool CanTakeCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCanTakeCargo_003Ek__BackingField;
			}
		}

		public bool CanExchangeCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCanExchangeCargo_003Ek__BackingField;
			}
		}

		public bool CanRemoveDrill
		{
			[CompilerGenerated]
			get
			{
				return _003CCanRemoveDrill_003Ek__BackingField;
			}
		}

		public bool IsBagVisible
		{
			get
			{
				return false;
			}
		}

		public bool IsMaskVisible
		{
			get
			{
				return false;
			}
		}

		public bool IsMaskByCustomizationVisible
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMaskByCustomizationVisible_003Ek__BackingField;
			}
		}

		public bool CanUseBollard
		{
			get
			{
				return false;
			}
		}

		public bool RemoveVehicleOnDisconnect
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveVehicleOnDisconnect_003Ek__BackingField;
			}
		}

		public bool SpawnVehicleLootOnSuicide
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnVehicleLootOnSuicide_003Ek__BackingField;
			}
		}

		public bool SpawnVehicleLootOnTeleport
		{
			get
			{
				return false;
			}
		}

		public bool CanJoinClanBattle
		{
			get
			{
				return false;
			}
		}

		public long MainMenuExitDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CMainMenuExitDelay_003Ek__BackingField;
			}
		}

		public IReadOnlyList<long> RespawnCooldowns
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnCooldowns_003Ek__BackingField;
			}
		}

		public long DeathStreakTimerDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CDeathStreakTimerDuration_003Ek__BackingField;
			}
		}

		public int KillCumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CKillCumulativePoints_003Ek__BackingField;
			}
		}

		public bool CanBeKnockedOut
		{
			get
			{
				return false;
			}
		}

		public bool CanUseMap
		{
			get
			{
				return false;
			}
		}

		public bool CanChargeCumulativeItem
		{
			[CompilerGenerated]
			get
			{
				return _003CCanChargeCumulativeItem_003Ek__BackingField;
			}
		}

		public bool IsBlockingBuildingReset
		{
			get
			{
				return false;
			}
		}

		public bool HasDetentionPoints
		{
			get
			{
				return false;
			}
		}

		public bool CanRentCar
		{
			get
			{
				return false;
			}
		}

		public bool CanInteractWithBuyer
		{
			get
			{
				return false;
			}
		}

		public bool CanLoseEverythingWhenResettingLayer
		{
			get
			{
				return false;
			}
		}

		public bool CanShoot
		{
			get
			{
				return false;
			}
		}

		public bool CanMeleeAttack
		{
			get
			{
				return false;
			}
		}

		public bool CanAim
		{
			get
			{
				return false;
			}
		}

		public bool CanReloadInHands
		{
			get
			{
				return false;
			}
		}

		public bool CanReloadInInventory
		{
			get
			{
				return false;
			}
		}

		public bool CanUseItemsInHands
		{
			get
			{
				return false;
			}
		}

		public bool CanThrow
		{
			get
			{
				return false;
			}
		}

		public bool CanUseCopRewardBox
		{
			get
			{
				return false;
			}
		}

		public bool CanShowArmor
		{
			get
			{
				return false;
			}
		}

		public bool IsOutsideLaw
		{
			get
			{
				return false;
			}
		}

		public bool CanUseSirenBuff
		{
			get
			{
				return false;
			}
		}

		public bool CanEquipCopPreset
		{
			get
			{
				return false;
			}
		}

		public bool CanUnlockVendorTreeNodes
		{
			get
			{
				return false;
			}
		}

		public bool CanWithdrawCash
		{
			get
			{
				return false;
			}
		}

		public bool CanOpenBankAccount
		{
			[CompilerGenerated]
			get
			{
				return _003CCanOpenBankAccount_003Ek__BackingField;
			}
		}

		public bool CanUseConsumableItem
		{
			get
			{
				return false;
			}
		}

		public bool CanUsePersonalRepository
		{
			get
			{
				return false;
			}
		}

		public bool CanUsePoliceBadgeRepository
		{
			get
			{
				return false;
			}
		}

		public bool CanExchangeCurrency
		{
			get
			{
				return false;
			}
		}

		public bool CanClaimInventoryItems
		{
			get
			{
				return false;
			}
		}

		public bool CanOfferBribe
		{
			get
			{
				return false;
			}
		}

		public bool CanAcceptBribe
		{
			get
			{
				return false;
			}
		}

		public bool CanTakeBattlePassPointsForKill
		{
			get
			{
				return false;
			}
		}

		public bool CanTriggerSoundUponLeavingACashZone
		{
			get
			{
				return false;
			}
		}

		public IReadOnlyList<UserTargetBattleDescription> TargetBattlesAfterDeathOrArrest
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetBattlesAfterDeathOrArrest_003Ek__BackingField;
			}
		}

		public IReadOnlyList<UserTargetBattleDescription> TargetBattlesAfterDisconnect
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetBattlesAfterDisconnect_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription(string id, int index, bool dropLootOnDeath, bool breakItemsOnDeath, bool diesOnLeave, bool diesOnBattleStopByPlayersCount, bool canTakeItemInHands, bool canDealDamage, bool canLootEntities, bool canUseTrader, bool canUnlock, bool ownedVehicleTrunkBreachAvailable, bool canArrestLoot, bool canRemoveDrill, float restoreHealthMax, long restoreHealthDelay, long restoreHealthPeriod, int restoreHealthAmount, bool canChangeInventory, bool canUseItemsInInventory, bool canVisibleSecurityAlarmMarkers, bool isMaskByCustomizationVisible, bool takesDamageThroughArmor, bool canUseHeal, bool canUseEquippedItemsFromInventory, bool nicknameSameRoleVisibleThroughWall, bool useLootBagSkin, bool canHackSecurityPanel, bool canRepairSecurityPanel, bool canScannedMetalDetector, bool isSurrenderCommandAvailable, bool canRespawn, bool needAutoRespawn, bool canSeeCopCarsWithPoliceRadio, bool canSeeKillLogsWithPoliceRadio, bool alwaysSeeKillLogs, bool canBreakColliders, bool canTakeCargo, bool useSpecialVehicle, VehicleGroupType specialVehicleGroupType, bool canExchangeCargo, bool canTakeCharacterLoot, bool canTakeVehicleLoot, bool removeVehicleOnDisconnect, bool spawnVehicleLootOnSuicide, long mainMenuExitDelay, IReadOnlyList<long> respawnCooldowns, long deathStreakTimerDuration, int killCumulativePoints, bool canChargeCumulativeItem, bool canOpenBankAccount, bool canSeeCopVehicleAlways, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDeathOrArrest, IReadOnlyList<UserTargetBattleDescription> targetBattlesAfterDisconnect)
			: base(null, 0)
		{
		}
	}
}
