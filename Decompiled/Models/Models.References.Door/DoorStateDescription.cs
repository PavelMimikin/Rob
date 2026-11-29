using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Door;

public class DoorStateDescription : EnumItem
{
	private static readonly Enum<DoorStateDescription> _enum;

	public static ReadOnlyEnum<DoorStateDescription> Enum => null;

	public static DoorStateDescription OpenedForward { get; }

	public static DoorStateDescription OpenedBackward { get; }

	public static DoorStateDescription Closed { get; }

	private DoorStateDescription(string id)
		: base(null, 0)
	{
	}
}
