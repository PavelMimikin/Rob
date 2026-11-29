using Models.Data.Settlement.PlotContainer;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.References.PlotContainers;

namespace Models.Models.PlotContainerInventory;

public class PlotContainerInventoryModel
{
	public int Id { get; }

	public IInventoryModel InventoryModel { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public PlotContainerInventoryModel(int id, PlotContainerInventoryData data, PlotContainerDescription plotContainerDescription)
	{
	}
}
