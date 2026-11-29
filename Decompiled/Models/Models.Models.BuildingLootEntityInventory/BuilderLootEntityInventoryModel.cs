using Models.Data.Settlement.Loot;
using Models.Models.CargoInventoryPages;
using Models.Models.InventoryPages;
using Models.Models.PrimitiveModel;
using Models.References.BuilderLoot;

namespace Models.Models.BuildingLootEntityInventory;

public class BuilderLootEntityInventoryModel
{
	public int Id { get; }

	public BuilderLootDescription Description { get; }

	public InventoryPagesModel InventoryPagesModel { get; }

	public CargoInventoryPagesModel CargoInventoryPagesModel { get; }

	public IPrimitiveModel<int> StartEntityId { get; }

	public IPrimitiveModel<string> OwnerNickname { get; }

	public IPrimitiveModel<string> OwnerClanTag { get; }

	public BuilderLootEntityInventoryModel(int id, BuilderLootEntityInventoryData data)
	{
	}

	public bool IsEmpty()
	{
		return false;
	}
}
