using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Water.Plot;

public class OutbuildingPlotWaterZoneSlotDescription : EnumItem
{
	private static readonly Enum<OutbuildingPlotWaterZoneSlotDescription> _enum;

	public static ReadOnlyEnum<OutbuildingPlotWaterZoneSlotDescription> Enum => null;

	public static OutbuildingPlotWaterZoneSlotDescription Slot0 { get; }

	private OutbuildingPlotWaterZoneSlotDescription(string id)
		: base(null, 0)
	{
	}
}
