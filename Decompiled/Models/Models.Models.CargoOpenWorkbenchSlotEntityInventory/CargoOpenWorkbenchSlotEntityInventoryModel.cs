using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;

namespace Models.Models.CargoOpenWorkbenchSlotEntityInventory;

public class CargoOpenWorkbenchSlotEntityInventoryModel
{
	public int Id { get; }

	public IInventoryModel Inventory { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public CargoOpenWorkbenchSlotEntityInventoryModel(int id, CargoOpenWorkbenchSlotPrivateData data)
	{
	}
}
