using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	public class UnavailableTargetActionsKeys : ScriptableObject
	{
		[field: Header("General")]
		[field: SerializeField]
		public LocalizedString InappropriateRole { get; private set; }

		[field: SerializeField]
		public LocalizedString CantPerform { get; private set; }

		[field: SerializeField]
		public LocalizedString MustStandUp { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableInWater { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableInKnockout { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableInHiddenObject { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableInDeath { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEnoughSpace { get; private set; }

		[field: SerializeField]
		public LocalizedString Unavailable { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableByRent { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableByAccess { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableByCooldown { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableWhenKnocked { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableInVehicle { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableByMoney { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableByCash { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableByUseAgain { get; private set; }

		[field: SerializeField]
		public LocalizedString EmptyObject { get; private set; }

		[field: SerializeField]
		public LocalizedString NotEnoughPlayers { get; private set; }

		[field: SerializeField]
		public LocalizedString HealthIsFull { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableBySecuritySystems { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableByDocument { get; private set; }

		[field: SerializeField]
		public LocalizedString NeedBankAccountInvalidDescription { get; private set; }

		[field: Header("Cop")]
		[field: SerializeField]
		public LocalizedString AvailableForCopDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableForCopDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeToCopNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableEquipment { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableNoCopPaid { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableCopPaidRole { get; private set; }

		[field: Header("Robber")]
		[field: SerializeField]
		public LocalizedString AvailableForRobberDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeToRobberNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString CantTalkWithRobberNotification { get; private set; }

		[field: Header("Citizen")]
		[field: SerializeField]
		public LocalizedString AvailableForCitizenDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ChangeToCitizenNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableBreachTrunkCitizenNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString CopRewardBoxIsNotEmpty { get; private set; }

		[field: SerializeField]
		public LocalizedString PartyMemberCopRewardBoxIsNotEmpty { get; private set; }

		[field: Header("Party Member")]
		[field: SerializeField]
		public LocalizedString UnavailableMemberKnocked { get; private set; }

		[field: Header("Settler")]
		[field: SerializeField]
		public LocalizedString AvailableForSettlersNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString AvailableForSectorSettlersNotification { get; private set; }

		[field: Header("Money Workbench")]
		[field: SerializeField]
		public LocalizedString AlreadyPooped { get; private set; }

		[field: SerializeField]
		public LocalizedString TableNotEmpty { get; private set; }

		[field: Header("Cargo")]
		[field: SerializeField]
		public LocalizedString CargoIsRequired { get; private set; }

		[field: SerializeField]
		public LocalizedString HandsOccupiedNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString CantPutCargo { get; private set; }

		[field: SerializeField]
		public LocalizedString HarvestIsNotRipe { get; private set; }

		[field: SerializeField]
		public LocalizedString CargoChargeIsEmpty { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableForExchange { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableForProduction { get; private set; }

		[field: SerializeField]
		public LocalizedString UnavailableProductionWithCargo { get; private set; }

		[field: Header("Furniture")]
		[field: SerializeField]
		public LocalizedString LootCargoOnWorkbenchUntilItsOpen { get; private set; }

		[field: SerializeField]
		public LocalizedString CreateWorkbenchNeedReagent { get; private set; }

		[field: SerializeField]
		public LocalizedString CreateWorkbenchInProgress { get; private set; }

		[field: SerializeField]
		public LocalizedString CreateWorkbenchBusySlot { get; private set; }

		[field: Header("Vehicles")]
		[field: SerializeField]
		public LocalizedString DontHaveCar { get; private set; }

		[field: SerializeField]
		public LocalizedString DontHaveHelicopter { get; private set; }

		[field: SerializeField]
		public LocalizedString TrunkBlockedNotificationString { get; private set; }

		[field: SerializeField]
		public LocalizedString NoCargos { get; private set; }

		[field: SerializeField]
		public LocalizedString NoRent { get; private set; }

		[field: SerializeField]
		public LocalizedString DrownedVehicle { get; private set; }

		[field: Header("Breach")]
		[field: SerializeField]
		public LocalizedString KeyRequiredNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString LockpickCantUse { get; private set; }

		[field: SerializeField]
		public LocalizedString LockpickRequiredNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString DrillRequiredNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString MiniDrillRequiredNotification { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString>.ReadOnly LootObjectUnavailableBecauseOfItem { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString>.ReadOnly BreachUnavailableBecauseOfItem { get; private set; }

		[field: SerializeField]
		public LocalizedString NoDoorAccessBecauseOfBreach { get; private set; }

		[field: SerializeField]
		public LocalizedString RepairBreachUnavailableByCooldown { get; private set; }

		[field: SerializeField]
		public LocalizedString DefenseBlockAlreadyRaided { get; private set; }

		[field: SerializeField]
		public LocalizedString CantUseWhenRaided { get; private set; }

		[field: Header("Access")]
		[field: SerializeField]
		public LocalizedString AccessInProgress { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString>.ReadOnly AccessUnavailableBecauseOfItem { get; private set; }

		[field: Header("Trader")]
		[field: SerializeField]
		public LocalizedString TraderIsBusyNotification { get; private set; }

		[field: SerializeField]
		public LocalizedString CharacterWontTalkWithYouWhileTutorialIncomplete { get; private set; }

		[field: Header("Location Events")]
		[field: SerializeField]
		public LocalizedString LocationEventIsPrepared { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly TalkInappropriateRole { get; private set; }

		[field: SerializeField]
		public LocalizedString CantTalkNow { get; private set; }

		[field: Header("Tax")]
		[field: SerializeField]
		public LocalizedString UnavailableByTaxCashLock { get; private set; }
	}
}
