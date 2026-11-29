using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.PrimitiveModel;

namespace Models.Models.LootEntityInventory;

public class LootEntityInventoryModel
{
	public int Id { get; }

	public IPrimitiveModel<string> Name { get; }

	public IPrimitiveModel<string> ClanTag { get; }

	public IPrimitiveModel<long> PublicId { get; }

	public IInventoryModel Inventory { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public LootEntityInventoryModel(int id, LootEntityInventoryData data)
	{
	}
}
