using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class NotificationKeys
	{
		[field: SerializeField]
		public LocalizedString BuildingReset { get; private set; }

		[field: SerializeField]
		public LocalizedString NoAmmo { get; private set; }

		[field: SerializeField]
		public LocalizedString WeaponIsBroken { get; private set; }

		[field: SerializeField]
		public LocalizedString VestIsBroken { get; private set; }

		[field: SerializeField]
		public LocalizedString EmptyHideObjectChecked { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEmptyHideObjectChecked { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotShotInCar { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotShotInHideObject { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotMeleeInCar { get; private set; }

		[field: SerializeField]
		public LocalizedString CanNotMeleeInHideObject { get; private set; }

		[field: SerializeField]
		public LocalizedString MemberIsFarToBeACop { get; private set; }

		[field: SerializeField]
		public LocalizedString VigilantNpcCall { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEnoughSpaceForItem { get; private set; }

		[field: SerializeField]
		public LocalizedString RobberInsideBuilding { get; private set; }

		[field: SerializeField]
		public LocalizedString CarSpawnDelay { get; private set; }

		[field: SerializeField]
		public LocalizedString CopSalaryLimitReached { get; private set; }

		[field: SerializeField]
		public LocalizedString LockedCar { get; private set; }

		[field: SerializeField]
		public LocalizedString LockedHelicopter { get; private set; }

		[field: SerializeField]
		public LocalizedString SafeDoorUnlockAttention { get; private set; }

		[field: SerializeField]
		public LocalizedString SafeDoorUnlockInProcess { get; private set; }

		[field: SerializeField]
		public LocalizedString SafeDoorUnlockFinished { get; private set; }

		[field: SerializeField]
		public LocalizedString TakeSettlementTax { get; private set; }

		[field: SerializeField]
		public LocalizedString TakeSettlementTaxReadyTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString TakeSettlementTaxReady { get; private set; }

		[field: SerializeField]
		public LocalizedString TakeConquestSettlementTaxReady { get; private set; }

		[field: SerializeField]
		public LocalizedString TakeConquestItemsCashRewardTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString TakeConquestItemsCashReward { get; private set; }

		[field: SerializeField]
		public LocalizedString CumulativeItemValueCharge { get; private set; }

		[field: SerializeField]
		public LocalizedString CumulativeItemCharged { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeRoleToCopLimit { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeRoleToCopCooldown { get; private set; }

		[field: SerializeField]
		public LocalizedString UserRequestsLimitNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString CollectionTableIsNotEmpty { get; private set; }

		[field: SerializeField]
		public LocalizedString NoFreeSpaceForHelicopter { get; private set; }

		[field: SerializeField]
		public Text TrunkAndUpgradesWhenRemoveVehicleDescription { get; private set; }

		[field: SerializeField]
		public Text TrunkAndUpgradesWhenReplaceVehicleDescription { get; private set; }

		[field: SerializeField]
		public Text TrunkAndUpgradesWhenReuseVehicleDescription { get; private set; }

		[field: SerializeField]
		public Text TrunkAndPartyWhenRemoveRentCarDescription { get; private set; }

		[field: SerializeField]
		public Text RemoveHelicopterVehicleDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString SpawnVehicleHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString UnableToPerformAction { get; private set; }

		[field: SerializeField]
		public LocalizedString UnableToEvictAction { get; private set; }

		[field: SerializeField]
		public LocalizedString BuySettlementTitle { get; private set; }

		[field: SerializeField]
		public Text<string> BuySettlementMessage { get; private set; }

		[field: SerializeField]
		public LocalizedString ReleaseSettlementMessage { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeBuilderCooldown { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeBuilderBlockByBreachObject { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeBuilderBlockByLootObject { get; private set; }

		[field: SerializeField]
		public LocalizedString ExitToMainMenuProcessWasInterrupted { get; private set; }

		[field: SerializeField]
		public LocalizedString PerformBuilderItemActionIsUnavailableDueToBuildingIsUnderRaidLock { get; private set; }

		[field: SerializeField]
		public LocalizedString BankAccountDepositOnlyAtMoneyWorkbench { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString> CantPerformTheBarterDealNoInventorySpace { get; private set; }

		[field: SerializeField]
		public Text<long>.ReadOnly ChatRestricted { get; private set; }

		[field: Header("Buffs")]
		[field: SerializeField]
		public LocalizedString TrafficViolations { get; private set; }

		[field: SerializeField]
		public LocalizedString WantedBuff { get; private set; }

		[field: Header("Point Of Interest")]
		[field: SerializeField]
		public LocalizedString PointOfInterestEmpty { get; private set; }

		[field: Header("Debt")]
		[field: SerializeField]
		public Text DebtFinished { get; private set; }

		[field: SerializeField]
		public Text RepaidDebt { get; private set; }
	}
}
