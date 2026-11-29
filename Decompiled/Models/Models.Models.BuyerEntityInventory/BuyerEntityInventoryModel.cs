using Models.Data;
using Models.Models.InventoryModel;

namespace Models.Models.BuyerEntityInventory;

public class BuyerEntityInventoryModel
{
	public int Id { get; }

	public IInventoryModel Inventory { get; }

	public BuyerEntityInventoryModel(int id, BuyerEntityInventoryData data)
	{
	}
}
