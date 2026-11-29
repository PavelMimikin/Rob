using Framework.Core.Identified;

namespace Models.References;

public class FurnitureTypeDescription : Identified
{
	public static FurnitureTypeDescription CollectionTable { get; }

	public static FurnitureTypeDescription CargoOpenWorkbench { get; }

	public static FurnitureTypeDescription CargoExchangeWorkbench { get; }

	public static FurnitureTypeDescription Storage { get; }

	public static FurnitureTypeDescription Shelving { get; }

	public static FurnitureTypeDescription CryptoWorkbench { get; }

	public static FurnitureTypeDescription CargoProductionWorkbench { get; }

	public static FurnitureTypeDescription CargoChargeWorkbench { get; }

	private FurnitureTypeDescription(string id)
		: base(null)
	{
	}
}
