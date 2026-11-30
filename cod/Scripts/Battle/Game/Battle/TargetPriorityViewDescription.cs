using UnityEngine;

namespace Game.Battle
{
	public class TargetPriorityViewDescription : ScriptableObject
	{
		[field: Header("Unavailable Priority")]
		[field: SerializeField]
		public TargetActionPriority UnavailableAction { get; private set; }

		[field: Header("BattleCharacter")]
		[field: SerializeField]
		public TargetActionPriority BattleCharacterContextInteraction { get; private set; }

		[field: SerializeField]
		public TargetActionPriority BattleCharacterArrestAction { get; private set; }

		[field: SerializeField]
		public TargetActionPriority BattleCharacterRevive { get; private set; }

		[field: SerializeField]
		public TargetActionPriority BattleCharacterAcceptBribe { get; private set; }

		[field: SerializeField]
		public TargetActionPriority BattleCharacterForceArrest { get; private set; }

		[field: Header("Vehicles")]
		[field: SerializeField]
		public TargetActionPriority VehicleAction { get; private set; }

		[field: SerializeField]
		public TargetActionPriority VehicleSpawner { get; private set; }

		[field: Header("RefillAmmo")]
		[field: SerializeField]
		public TargetActionPriority RefillAmmo { get; private set; }

		[field: Header("Cash Withdrawal")]
		[field: SerializeField]
		public TargetActionPriority CashWithdrawal { get; private set; }

		[field: Header("Bank Manager")]
		[field: SerializeField]
		public TargetActionPriority BankManager { get; private set; }

		[field: Header("Container")]
		[field: SerializeField]
		public TargetActionPriority ContainerHigh { get; private set; }

		[field: Header("Door")]
		[field: SerializeField]
		public TargetActionPriority DoorAction { get; private set; }

		[field: SerializeField]
		public TargetActionPriority CloseDoorAction { get; private set; }

		[field: Header("HideObject")]
		[field: SerializeField]
		public TargetActionPriority HideObjectAction { get; private set; }

		[field: Header("Loot")]
		[field: SerializeField]
		public TargetActionPriority LootAction { get; private set; }

		[field: Header("LootNode")]
		[field: SerializeField]
		public TargetActionPriority LootNodeAction { get; private set; }

		[field: Header("Cumulative Charger")]
		[field: SerializeField]
		public TargetActionPriority CumulativeChargeAction { get; private set; }

		[field: Header("LootObject")]
		[field: SerializeField]
		public TargetActionPriority LootObjectTake { get; private set; }

		[field: Header("Npc")]
		[field: SerializeField]
		public TargetActionPriority NpcAction { get; private set; }

		[field: Header("SecurityPanel")]
		[field: SerializeField]
		public TargetActionPriority SecurityPanelAction { get; private set; }

		[field: Header("Breakable collider")]
		[field: SerializeField]
		public TargetActionPriority BreakColliderAction { get; private set; }

		[field: Header("Cargo")]
		[field: SerializeField]
		public TargetActionPriority CargoAction { get; private set; }

		[field: Header("Bank Safe")]
		[field: SerializeField]
		public TargetActionPriority DrillAction { get; private set; }

		[field: SerializeField]
		public TargetActionPriority CloseSafeAction { get; private set; }

		[field: Header("Collection Table")]
		[field: SerializeField]
		public TargetActionPriority OpenCollectionTable { get; private set; }

		[field: Header("Workbench")]
		[field: SerializeField]
		public TargetActionPriority InteractWorkbenchAction { get; private set; }

		[field: SerializeField]
		public TargetActionPriority InteractShelvingAction { get; private set; }

		[field: SerializeField]
		public TargetActionPriority InteractMoneyWorkbenchAction { get; private set; }

		[field: Header("VehicleLoot")]
		[field: SerializeField]
		public TargetActionPriority VehicleLoot { get; private set; }

		[field: Header("StorageBox")]
		[field: SerializeField]
		public TargetActionPriority StorageBoxOpen { get; private set; }

		[field: Header("PlotContainer")]
		[field: SerializeField]
		public TargetActionPriority PlotContainerOpen { get; private set; }

		[field: Header("Switch")]
		[field: SerializeField]
		public TargetActionPriority TriggerSwitch { get; private set; }

		[field: Header("CargoSell")]
		[field: SerializeField]
		public TargetActionPriority TriggerCargoSell { get; private set; }

		[field: Header("CargoExchange")]
		[field: SerializeField]
		public TargetActionPriority CargoExchange { get; private set; }

		[field: Header("ClanBattleConquest")]
		[field: SerializeField]
		public TargetActionPriority ClanBattleConquestOpen { get; private set; }

		[field: Header("CopJob")]
		[field: SerializeField]
		public TargetActionPriority CopJob { get; private set; }

		[field: Header("Laptop")]
		[field: SerializeField]
		public TargetActionPriority LaptopAction { get; private set; }

		[field: Header("Customization")]
		[field: SerializeField]
		public TargetActionPriority Customization { get; private set; }

		[field: Header("PlanningBoard")]
		[field: SerializeField]
		public TargetActionPriority PlanningBoard { get; private set; }

		[field: Header("Mailbox")]
		[field: SerializeField]
		public TargetActionPriority Mailbox { get; private set; }

		[field: Header("GunsmithBench")]
		[field: SerializeField]
		public TargetActionPriority GunsmithBench { get; private set; }

		[field: Header("CarBench")]
		[field: SerializeField]
		public TargetActionPriority CarBench { get; private set; }

		[field: Header("HelicopterBench")]
		[field: SerializeField]
		public TargetActionPriority HelicopterBench { get; private set; }

		[field: Header("VehicleSkinsBench")]
		[field: SerializeField]
		public TargetActionPriority VehicleSkinsBench { get; private set; }

		[field: Header("TaxPoint")]
		[field: SerializeField]
		public TargetActionPriority CollectTaxes { get; private set; }

		[field: Header("Builder")]
		[field: SerializeField]
		public TargetActionPriority Builder { get; private set; }

		[field: Header("Ordinary Objects")]
		[field: SerializeField]
		public TargetActionPriority OrdinaryObject { get; private set; }

		[field: Header("Tutorial")]
		[field: SerializeField]
		public TargetActionPriority Tutorial { get; private set; }

		[field: Header("Roulette")]
		[field: SerializeField]
		public TargetActionPriority Roulette { get; private set; }

		[field: Header("Defense Block")]
		[field: SerializeField]
		public TargetActionPriority DefenseBlock { get; private set; }

		[field: Header("Access")]
		[field: SerializeField]
		public TargetActionPriority Access { get; private set; }

		[field: Header("Point Of Interest")]
		[field: SerializeField]
		public TargetActionPriority PointOfInterest { get; private set; }
	}
}
