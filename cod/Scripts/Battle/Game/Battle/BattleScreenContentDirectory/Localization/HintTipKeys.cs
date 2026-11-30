using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	public class HintTipKeys : ScriptableObject
	{
		[field: Header("General")]
		[field: SerializeField]
		public LocalizedString Open { get; private set; }

		[field: SerializeField]
		public LocalizedString Close { get; private set; }

		[field: SerializeField]
		public LocalizedString Use { get; private set; }

		[field: SerializeField]
		public LocalizedString Take { get; private set; }

		[field: SerializeField]
		public LocalizedString Steal { get; private set; }

		[field: SerializeField]
		public LocalizedString Interact { get; private set; }

		[field: SerializeField]
		public LocalizedString Inspect { get; private set; }

		[field: SerializeField]
		public LocalizedString Enable { get; private set; }

		[field: SerializeField]
		public LocalizedString Disable { get; private set; }

		[field: SerializeField]
		public LocalizedString Break { get; private set; }

		[field: SerializeField]
		public LocalizedString TakeMoney { get; private set; }

		[field: SerializeField]
		public LocalizedString Switch { get; private set; }

		[field: SerializeField]
		public LocalizedString Rent { get; private set; }

		[field: SerializeField]
		public LocalizedString ClearMoney { get; private set; }

		[field: Header("Characters")]
		[field: SerializeField]
		public LocalizedString Help { get; private set; }

		[field: SerializeField]
		public LocalizedString Talk { get; private set; }

		[field: SerializeField]
		public LocalizedString Trade { get; private set; }

		[field: Header("Roulette")]
		[field: SerializeField]
		public LocalizedString Play { get; private set; }

		[field: SerializeField]
		public LocalizedString Exchange { get; private set; }

		[field: Header("Cop Job")]
		[field: SerializeField]
		public LocalizedString BecomeCop { get; private set; }

		[field: SerializeField]
		public LocalizedString FinishCopJob { get; private set; }

		[field: SerializeField]
		public LocalizedString RefillCopAmmo { get; private set; }

		[field: SerializeField]
		public LocalizedString ArrestRobber { get; private set; }

		[field: SerializeField]
		public LocalizedString ArrestLoot { get; private set; }

		[field: SerializeField]
		public LocalizedString ArrestCargo { get; private set; }

		[field: SerializeField]
		public LocalizedString ArrestContent { get; private set; }

		[field: SerializeField]
		public LocalizedString InterruptArrestedRobber { get; private set; }

		[field: SerializeField]
		public LocalizedString AcceptBribe { get; private set; }

		[field: SerializeField]
		public LocalizedString ForceArrestTarget { get; private set; }

		[field: SerializeField]
		public LocalizedString ManageEquip { get; private set; }

		[field: SerializeField]
		public LocalizedString GetCopPaid { get; private set; }

		[field: SerializeField]
		public LocalizedString EndCopService { get; private set; }

		[field: Header("Breach/Raid")]
		[field: SerializeField]
		public LocalizedString Breach { get; private set; }

		[field: SerializeField]
		public LocalizedString RepairBreach { get; private set; }

		[field: Header("Hide Object")]
		[field: SerializeField]
		public LocalizedString HideInObject { get; private set; }

		[field: SerializeField]
		public LocalizedString LeaveHideObject { get; private set; }

		[field: SerializeField]
		public LocalizedString CheckHideObject { get; private set; }

		[field: Header("Unlocking")]
		[field: SerializeField]
		public LocalizedString Unlock { get; private set; }

		[field: SerializeField]
		public Text<int> UnlockWithLockpick { get; private set; }

		[field: SerializeField]
		public LocalizedString UnlockWithKeyString { get; private set; }

		[field: SerializeField]
		public LocalizedString SetMiniDrill { get; private set; }

		[field: SerializeField]
		public LocalizedString RemoveMiniDrill { get; private set; }

		[field: Header("Cargo")]
		[field: SerializeField]
		public LocalizedString TakeCargo { get; private set; }

		[field: SerializeField]
		public LocalizedString PutCargo { get; private set; }

		[field: SerializeField]
		public LocalizedString LookAtCargo { get; private set; }

		[field: SerializeField]
		public LocalizedString PutCargoOnOpenWorkbenchCommonType { get; private set; }

		[field: SerializeField]
		public LocalizedString PutCargoOnOpenWorkbenchLaboratoryType { get; private set; }

		[field: SerializeField]
		public LocalizedString LootCargoOpenWorkbenchCommonType { get; private set; }

		[field: SerializeField]
		public LocalizedString LootCargoOpenWorkbenchLaboratoryType { get; private set; }

		[field: SerializeField]
		public LocalizedString PutCargoOnExchangeWorkbench { get; private set; }

		[field: SerializeField]
		public LocalizedString PutCargoOnChargeWorkbench { get; private set; }

		[field: SerializeField]
		public LocalizedString PutCargoOnProductionWorkbench { get; private set; }

		[field: SerializeField]
		public LocalizedString PutCargoOnShelving { get; private set; }

		[field: SerializeField]
		public LocalizedString ObserveCargoOnShelving { get; private set; }

		[field: SerializeField]
		public LocalizedString Harvest { get; private set; }

		[field: SerializeField]
		public LocalizedString StopReagentProcess { get; private set; }

		[field: Header("Bank")]
		[field: SerializeField]
		public LocalizedString Atm { get; private set; }

		[field: SerializeField]
		public Text<Money>.ReadOnly OpenBankAccount { get; private set; }

		[field: SerializeField]
		public LocalizedString CurrencyExchange { get; private set; }

		[field: SerializeField]
		public LocalizedString BankAccountDeposit { get; private set; }

		[field: Header("Bank Safe")]
		[field: SerializeField]
		public Text<int> StartDrill { get; private set; }

		[field: SerializeField]
		public LocalizedString RemoveDrill { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseSafe { get; private set; }

		[field: Header("Vehicles")]
		[field: SerializeField]
		public LocalizedString EnterCar { get; private set; }

		[field: SerializeField]
		public LocalizedString LeaveCar { get; private set; }

		[field: SerializeField]
		public LocalizedString OpenTrunk { get; private set; }

		[field: SerializeField]
		public LocalizedString SpawnCar { get; private set; }

		[field: SerializeField]
		public LocalizedString SpawnHelicopter { get; private set; }

		[field: SerializeField]
		public LocalizedString SpawnParking { get; private set; }

		[field: SerializeField]
		public LocalizedString TeleportCar { get; private set; }

		[field: SerializeField]
		public LocalizedString TeleportHelicopter { get; private set; }

		[field: Header("Tax")]
		[field: SerializeField]
		public LocalizedString CollectTaxes { get; private set; }

		[field: Header("Builder")]
		[field: SerializeField]
		public LocalizedString Builder { get; private set; }

		[field: SerializeField]
		public LocalizedString BuilderMoveHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString BuilderMoveDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString MainBuildingMoveDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString StorageSwapDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString CargoProductionWorkbenchMoveDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString UnlockPlot { get; private set; }

		[field: SerializeField]
		public LocalizedString Eviction { get; private set; }

		[field: Header("Money Workbench Poop")]
		[field: SerializeField]
		public LocalizedString MakePoopPile { get; private set; }

		[field: SerializeField]
		public LocalizedString RemovePoopPile { get; private set; }

		[field: Header("Furniture")]
		[field: SerializeField]
		public LocalizedString OpenStorageBox { get; private set; }

		[field: SerializeField]
		public LocalizedString ObserveMoneyWorkbench { get; private set; }

		[field: SerializeField]
		public LocalizedString OpenBlinds { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseBlinds { get; private set; }

		[field: SerializeField]
		public LocalizedString Heal { get; private set; }

		[field: Header("Prison")]
		[field: SerializeField]
		public LocalizedString Escape { get; private set; }

		[field: SerializeField]
		public LocalizedString UnlockTattoo { get; private set; }

		[field: Header("Defense Block")]
		[field: SerializeField]
		public LocalizedString Repair { get; private set; }

		[field: SerializeField]
		public LocalizedString Raid { get; private set; }

		[field: Header("Access")]
		[field: SerializeField]
		public LocalizedString GetAccess { get; private set; }

		[field: SerializeField]
		public LocalizedString ResetAccess { get; private set; }

		[field: SerializeField]
		public LocalizedString RepairAccess { get; private set; }

		[field: Header("Personal Repository")]
		[field: SerializeField]
		public LocalizedString PersonalRepository { get; private set; }

		[field: Header("Police Badge Repository")]
		[field: SerializeField]
		public LocalizedString PoliceBadgeRepository { get; private set; }

		[field: Header("Mailbox")]
		[field: SerializeField]
		public LocalizedString OpenMailbox { get; private set; }

		[field: Header("Debt")]
		[field: SerializeField]
		public Text<Money>.ReadOnly PayDebt { get; private set; }
	}
}
