using Game.Battle.Entities.Player.Models;
using Game.Battle.Inventory;
using Models.Models.PlotContainerInventory;

namespace Game.Battle.EntityModel.PlotContainer;

public class PlotContainerInventoryEntityModel : EntityModel
{
	public PlotContainerInventoryModel ServerModel { get; }

	public BusySlotsModel BusySlotsModel { get; }

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel { get; }

	public InventoryShadowAreaModel ShadowAreaModel { get; }

	public PlotContainerInventoryEntityModel(int id, PlotContainerInventoryModel model)
		: base(0)
	{
	}
}
