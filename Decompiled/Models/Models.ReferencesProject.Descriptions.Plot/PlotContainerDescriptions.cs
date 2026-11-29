using System;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.PlotContainers;

namespace Models.ReferencesProject.Descriptions.Plot;

public static class PlotContainerDescriptions
{
	private static readonly Enum<PlotContainerDescription> _enum;

	public static ReadOnlyEnum<PlotContainerDescription> Enum => null;

	public static PlotContainerDescription BedroomSmall0 { get; }

	public static PlotContainerDescription BedroomSmall1 { get; }

	public static PlotContainerDescription BedroomMedium0 { get; }

	public static PlotContainerDescription KitchenSmall0 { get; }

	public static PlotContainerDescription KitchenMedium0 { get; }

	public static PlotContainerDescription ToiletSmall0 { get; }

	public static PlotContainerDescription ToiletSmall1 { get; }

	private static PlotContainerDescription New(string id, Func<InventoryCellsSizeDescription> inventoryCellsSizeDescriptionFunc, long breachTime)
	{
		return null;
	}
}
