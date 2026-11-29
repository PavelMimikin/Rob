using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using Models.Models.StorageBoxInventory;

namespace Game.Battle.EntityModel.StorageBox.Models;

public class StorageBoxInventoryEntityModel : EntityModel
{
	public StorageBoxInventoryModel ServerModel { get; }

	public BusySlotsModel BusySlotsModel { get; }

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel { get; }

	public InventoryShadowAreaModel ShadowAreaModel { get; }

	public StorageBoxInventoryEntityModel(int id, StorageBoxInventoryModel model)
		: base(0)
	{
	}
}
