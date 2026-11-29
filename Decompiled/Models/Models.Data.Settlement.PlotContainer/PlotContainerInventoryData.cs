using Framework.Replication.Data;

namespace Models.Data.Settlement.PlotContainer;

public class PlotContainerInventoryData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public PlotContainerInventoryData()
	{
	}

	public PlotContainerInventoryData(InventoryData inventory, InventoryRevealIdData inventoryRevealIdData)
	{
	}
}
