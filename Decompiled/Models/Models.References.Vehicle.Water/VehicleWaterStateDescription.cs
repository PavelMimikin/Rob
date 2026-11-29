using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Vehicle.Water;

public class VehicleWaterStateDescription : EnumItem
{
	private static readonly Enum<VehicleWaterStateDescription> _enum;

	public static ReadOnlyEnum<VehicleWaterStateDescription> Enum => null;

	public static VehicleWaterStateDescription NotInWater { get; }

	public static VehicleWaterStateDescription UnderWater { get; }

	private VehicleWaterStateDescription(string id)
		: base(null, 0)
	{
	}
}
