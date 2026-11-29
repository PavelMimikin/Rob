using System;
using Framework.Replication.Enum;
using Models.References.Builder;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.PlotBuilding;

public static class PlotBuildingDecoderDescriptions
{
	private static readonly Enum<PlotBuildingDecoderDescription> _enum;

	public static ReadOnlyEnum<PlotBuildingDecoderDescription> Enum => null;

	public static PlotBuildingDecoderDescription Uncommon { get; }

	public static PlotBuildingDecoderDescription Epic { get; }

	public static PlotBuildingDecoderDescription Legendary { get; }

	private static PlotBuildingDecoderDescription New(string id, int defensePoints, long castDuration, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
