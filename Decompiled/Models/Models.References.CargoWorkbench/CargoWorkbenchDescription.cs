using Models.References.CargoExchangeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Models.References.CargoWorkbench;

public class CargoWorkbenchDescription
{
	public CargoOpenWorkbenchDescription OpenWorkbenchDescription { get; }

	public bool IsOpenWorkbench => false;

	public CargoExchangeWorkbenchDescription ExchangeWorkbenchDescription { get; }

	public bool IsExchangeWorkbench => false;

	public CargoWorkbenchDescription(CargoOpenWorkbenchDescription openWorkbenchDescription)
	{
	}

	public CargoWorkbenchDescription(CargoExchangeWorkbenchDescription exchangeWorkbenchDescription)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
