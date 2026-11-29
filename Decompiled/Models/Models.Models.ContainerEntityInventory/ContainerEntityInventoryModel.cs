using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;

namespace Models.Models.ContainerEntityInventory;

public class ContainerEntityInventoryModel
{
	public int Id { get; }

	public IInventoryModel Inventory { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public ContainerEntityInventoryModel(int id, ContainerEntityInventoryData data)
	{
	}
}
