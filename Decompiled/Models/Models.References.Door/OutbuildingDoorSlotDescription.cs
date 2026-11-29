using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Door;

public class OutbuildingDoorSlotDescription : EnumItem
{
	private static readonly Enum<OutbuildingDoorSlotDescription> _enum;

	public static ReadOnlyEnum<OutbuildingDoorSlotDescription> Enum => null;

	public static OutbuildingDoorSlotDescription Slot0 { get; }

	public static OutbuildingDoorSlotDescription Slot1 { get; }

	private OutbuildingDoorSlotDescription(string id)
		: base(null, 0)
	{
	}
}
