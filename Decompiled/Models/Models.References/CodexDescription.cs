using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class CodexDescription : EnumItem
{
	private static readonly Enum<CodexDescription> _enum;

	public static ReadOnlyEnum<CodexDescription> Enum => null;

	public static CodexDescription PlotBuilder { get; }

	public static CodexDescription VehicleKeyholder { get; }

	public static CodexDescription LeaveLocation { get; }

	public static CodexDescription EnterLocation { get; }

	public static CodexDescription CityRoles { get; }

	public static CodexDescription BecomeRobber { get; }

	public static CodexDescription SetFurniture { get; }

	public static CodexDescription PlotLaptop { get; }

	public static CodexDescription MoneyWorkbench { get; }

	public static CodexDescription CollectionWorkbench { get; }

	public static CodexDescription BecomeCop { get; }

	public static CodexDescription ArrestingRobber { get; }

	public static CodexDescription CargoOpenWorkbench { get; }

	public static CodexDescription ImprisonmentYears { get; }

	public static CodexDescription RentVehicle { get; }

	public static CodexDescription PrisonEscape { get; }

	public static CodexDescription BuilderDefensePanel { get; }

	public static CodexDescription FirstAidCabinet { get; }

	public static CodexDescription RobberAuthority { get; }

	public static CodexDescription HoldingCell { get; }

	public static CodexDescription Roulette { get; }

	public static CodexDescription ClanConquest { get; }

	public static CodexDescription VehicleTrunk { get; }

	public static CodexDescription Сonfiscation { get; }

	public static CodexDescription VehicleHood { get; }

	public static CodexDescription Trader { get; }

	public static CodexDescription TaxPoint { get; }

	public static CodexDescription CargoSeller { get; }

	public static CodexDescription CargoExchanger { get; }

	public static CodexDescription LabWorkbench { get; }

	public static CodexDescription BankVault { get; }

	public static CodexDescription StolenCargo { get; }

	public static CodexDescription GardenBed { get; }

	public static CodexDescription CopReinforcement { get; }

	public static CodexDescription Keys { get; }

	public static CodexDescription VendorTree { get; }

	public static CodexDescription BuyPlot { get; }

	public static CodexDescription BuySettlement { get; }

	public static CodexDescription Barter { get; }

	public static CodexDescription CashWithdrawal { get; }

	private CodexDescription(string id)
		: base(null, 0)
	{
	}
}
