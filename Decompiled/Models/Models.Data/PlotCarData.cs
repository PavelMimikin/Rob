using Framework.Replication.Data.Primitive;
using Models.Data.Car;
using Models.Data.Settlement.Vehicle;
using Models.References.Car;

namespace Models.Data;

public class PlotCarData : PlotVehicleData<CarDescription>
{
	public IPrimitiveData<bool> IsHoodOpened { get; }

	public CarUpgradesSlotsData UpgradesSlots { get; }

	public PlotCarData(DatabaseCarSlotData data)
		: base((DatabaseVehicleSlotData<CarDescription>)null)
	{
	}
}
