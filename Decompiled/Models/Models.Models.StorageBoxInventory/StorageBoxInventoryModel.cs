using Models.Data.Settlement.Storage;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.References.Storage;

namespace Models.Models.StorageBoxInventory;

public class StorageBoxInventoryModel
{
	public int Id { get; }

	public IInventoryModel InventoryModel { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public StorageBoxInventoryModel(int id, StorageBoxInventoryData data, StorageDescription storageDescription)
	{
	}
}
