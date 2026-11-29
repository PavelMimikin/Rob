using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions;

public static class InventoryItemsPriceDescriptions
{
	private static readonly Enum<InventoryItemsPriceDescription> _enum;

	public static ReadOnlyEnum<InventoryItemsPriceDescription> Enum => null;

	public static InventoryItemsPriceDescription Tier1PlotPrice { get; }

	public static InventoryItemsPriceDescription Tier2PlotPrice { get; }

	public static InventoryItemsPriceDescription Tier3PlotPrice { get; }

	public static InventoryItemsPriceDescription Tier1SettlementPrice { get; }

	public static InventoryItemsPriceDescription Tier2SettlementPrice { get; }

	public static InventoryItemsPriceDescription Tier3SettlementPrice { get; }

	public static InventoryItemsPriceDescription Tier1SettlementBuildingPrice { get; }

	public static InventoryItemsPriceDescription Tier2SettlementBuildingPrice { get; }

	public static InventoryItemsPriceDescription Tier3SettlementBuildingPrice { get; }

	public static InventoryItemsPriceDescription Tier1SettlementBuildingPlotPrice { get; }

	public static InventoryItemsPriceDescription Tier2SettlementBuildingPlotPrice { get; }

	public static InventoryItemsPriceDescription Tier3SettlementBuildingPlotPrice { get; }

	public static InventoryItemsPriceDescription Tier1LocalMovePlotPrice { get; }

	public static InventoryItemsPriceDescription Tier2LocalMovePlotPrice { get; }

	public static InventoryItemsPriceDescription Tier3LocalMovePlotPrice { get; }

	private static InventoryItemsPriceDescription New(string id, IReadOnlyList<InventoryItemWithAmount> items)
	{
		return null;
	}
}
