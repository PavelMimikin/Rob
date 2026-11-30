using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	public class HintTargetNames : ScriptableObject
	{
		[field: Header("General")]
		[field: SerializeField]
		public LocalizedString NameWithLoupe { get; private set; }

		[field: Header("Loot")]
		[field: SerializeField]
		public LocalizedString Loot { get; private set; }

		[field: SerializeField]
		public LocalizedString FurnitureLoot { get; private set; }

		[field: SerializeField]
		public LocalizedString BuildingLoot { get; private set; }

		[field: Header("Vehicles")]
		[field: SerializeField]
		public LocalizedString CarBench { get; private set; }

		[field: SerializeField]
		public LocalizedString ParkingCar { get; private set; }

		[field: SerializeField]
		public LocalizedString HelicopterBench { get; private set; }

		[field: SerializeField]
		public LocalizedString ParkingHelicopter { get; private set; }

		[field: SerializeField]
		public LocalizedString Trunk { get; private set; }

		[field: SerializeField]
		public LocalizedString Hood { get; private set; }

		[field: SerializeField]
		public LocalizedString Undercarriage { get; private set; }

		[field: Header("Buildings")]
		[field: SerializeField]
		public LocalizedString UnlockPlotObject { get; private set; }

		[field: SerializeField]
		public LocalizedString Plot { get; private set; }

		[field: SerializeField]
		public LocalizedString MainBuilding { get; private set; }

		[field: SerializeField]
		public LocalizedString Outbuildings { get; private set; }

		[field: Header("Furniture")]
		[field: SerializeField]
		public LocalizedString Laptop { get; private set; }

		[field: SerializeField]
		public LocalizedString Mirror { get; private set; }

		[field: SerializeField]
		public LocalizedString WindowBlinds { get; private set; }

		[field: SerializeField]
		public LocalizedString PlanningBoard { get; private set; }

		[field: SerializeField]
		public LocalizedString Mailbox { get; private set; }

		[field: SerializeField]
		public LocalizedString MoneyWorkbench { get; private set; }

		[field: SerializeField]
		public LocalizedString DefenseBlock { get; private set; }

		[field: SerializeField]
		public LocalizedString FirstAidCabinet { get; private set; }

		[field: SerializeField]
		public LocalizedString CashWithdrawal { get; private set; }

		[field: Header("Tax")]
		[field: SerializeField]
		public LocalizedString TaxPoint { get; private set; }

		[field: SerializeField]
		public LocalizedString TaxCashPileName { get; private set; }

		[field: Header("Prison")]
		[field: SerializeField]
		public LocalizedString PrisonEscape { get; private set; }

		[field: SerializeField]
		public LocalizedString TattooUnlocker { get; private set; }

		[field: Header("Cop Job")]
		[field: SerializeField]
		public LocalizedString CopJob { get; private set; }

		[field: SerializeField]
		public LocalizedString PoliceLocker { get; private set; }

		[field: Header("Buyer")]
		[field: SerializeField]
		public LocalizedString BuyerName { get; private set; }

		[field: Header("Barter")]
		[field: SerializeField]
		public LocalizedString BarterTraderName { get; private set; }

		[field: Header("Roulette")]
		[field: SerializeField]
		public LocalizedString RouletteName { get; private set; }

		[field: Header("Defense Block")]
		[field: SerializeField]
		public LocalizedString DefenseBlockName { get; private set; }
	}
}
