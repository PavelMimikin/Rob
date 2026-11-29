using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class LocationEventDescription : EnumItem
{
	private static readonly Enum<LocationEventDescription> _enum;

	public static ReadOnlyEnum<LocationEventDescription> Enum => null;

	public long EventTime { get; }

	public long PrepareTime { get; }

	public long CargoInteractionTime { get; }

	public static LocationEventDescription CargoDelivery { get; }

	public static LocationEventDescription TakeCargo { get; }

	public static LocationEventDescription UnlockContainer { get; }

	private LocationEventDescription(string id, long eventTime, long prepareTime, long cargoInteractionTime)
		: base(null, 0)
	{
	}
}
