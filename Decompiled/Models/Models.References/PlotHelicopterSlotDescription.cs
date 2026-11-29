using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class PlotHelicopterSlotDescription : EnumItem
{
	private static readonly Enum<PlotHelicopterSlotDescription> _enum;

	public static ReadOnlyEnum<PlotHelicopterSlotDescription> Enum => null;

	public static PlotHelicopterSlotDescription Slot0 { get; }

	private PlotHelicopterSlotDescription(string id)
		: base(null, 0)
	{
	}
}
