using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Door;

public class CompoundWallDoorSlotDescription : EnumItem
{
	private static readonly Enum<CompoundWallDoorSlotDescription> _enum;

	public static ReadOnlyEnum<CompoundWallDoorSlotDescription> Enum => null;

	public static CompoundWallDoorSlotDescription Slot0 { get; }

	public static CompoundWallDoorSlotDescription Slot1 { get; }

	public static CompoundWallDoorSlotDescription Slot2 { get; }

	private CompoundWallDoorSlotDescription(string id)
		: base(null, 0)
	{
	}
}
