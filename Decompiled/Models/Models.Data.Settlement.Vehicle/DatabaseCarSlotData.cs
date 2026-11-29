using Framework.Replication.Enum;
using Models.Data.Car;
using Models.References.Car;

namespace Models.Data.Settlement.Vehicle;

public class DatabaseCarSlotData : DatabaseVehicleSlotData<CarDescription>
{
	public CarUpgradesSlotsData UpgradesSlots { get; }

	public DatabaseCarSlotData()
		: base((ReadOnlyEnum<CarDescription>)null)
	{
	}
}
