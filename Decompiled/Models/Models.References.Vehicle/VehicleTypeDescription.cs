using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Vehicle;

public class VehicleTypeDescription : EnumItem
{
	private static readonly Enum<VehicleTypeDescription> _enum;

	public static ReadOnlyEnum<VehicleTypeDescription> Enum => null;

	public static VehicleTypeDescription Car { get; }

	public static VehicleTypeDescription Helicopter { get; }

	private VehicleTypeDescription(string id)
		: base(null, 0)
	{
	}
}
