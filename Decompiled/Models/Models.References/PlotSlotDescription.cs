using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class PlotSlotDescription : EnumItem
{
	private static readonly Enum<PlotSlotDescription> _enum;

	public static ReadOnlyEnum<PlotSlotDescription> Enum => null;

	public static PlotSlotDescription Slot0 { get; }

	public static PlotSlotDescription Slot1 { get; }

	public static PlotSlotDescription Slot2 { get; }

	public static PlotSlotDescription Slot3 { get; }

	public static PlotSlotDescription Slot4 { get; }

	public static PlotSlotDescription Slot5 { get; }

	public static PlotSlotDescription Slot6 { get; }

	public static PlotSlotDescription Slot7 { get; }

	public static PlotSlotDescription Slot8 { get; }

	public static PlotSlotDescription Slot9 { get; }

	private PlotSlotDescription(string id)
		: base(null, 0)
	{
	}
}
