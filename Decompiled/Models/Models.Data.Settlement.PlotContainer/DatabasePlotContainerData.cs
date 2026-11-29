using Framework.Replication.Data;

namespace Models.Data.Settlement.PlotContainer;

public class DatabasePlotContainerData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public BreachEntityData BreachEntityData { get; }
}
