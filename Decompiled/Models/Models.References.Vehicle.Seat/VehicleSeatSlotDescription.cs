using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Vehicle.Seat;

public class VehicleSeatSlotDescription : EnumItem
{
	private static readonly Enum<VehicleSeatSlotDescription> _enum;

	public static ReadOnlyEnum<VehicleSeatSlotDescription> Enum => null;

	public static VehicleSeatSlotDescription Slot0 { get; }

	public static VehicleSeatSlotDescription Slot1 { get; }

	public static VehicleSeatSlotDescription Slot2 { get; }

	public static VehicleSeatSlotDescription Slot3 { get; }

	public static VehicleSeatSlotDescription Slot4 { get; }

	public static VehicleSeatSlotDescription Slot5 { get; }

	private VehicleSeatSlotDescription(string id)
		: base(null, 0)
	{
	}
}
