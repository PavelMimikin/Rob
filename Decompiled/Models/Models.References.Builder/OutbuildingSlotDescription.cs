using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Builder;

public class OutbuildingSlotDescription : EnumItem
{
	private static readonly Enum<OutbuildingSlotDescription> _enum;

	public static ReadOnlyEnum<OutbuildingSlotDescription> Enum => null;

	public static OutbuildingSlotDescription Slot0 { get; }

	public static OutbuildingSlotDescription Slot1 { get; }

	private OutbuildingSlotDescription(string id)
		: base(null, 0)
	{
	}
}
