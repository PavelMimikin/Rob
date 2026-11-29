using Models.Data.FurnitureLoot;
using Models.Models.CargoInventoryPages;
using Models.Models.InventoryPages;
using Models.Models.PrimitiveModel;

namespace Models.Models.FurnitureLootEntityInventory;

public class FurnitureLootEntityInventoryModel
{
	public int Id { get; }

	public IPrimitiveModel<string> Name { get; }

	public IPrimitiveModel<string> ClanTag { get; }

	public InventoryPagesModel InventoryPagesModel { get; }

	public CargoInventoryPagesModel CargoInventoryPagesModel { get; }

	public FurnitureLootEntityInventoryModel(int id, FurnitureLootEntityInventoryData data)
	{
	}

	public bool IsEmpty()
	{
		return false;
	}
}
