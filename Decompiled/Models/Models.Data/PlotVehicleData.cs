using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.EnumItem;
using Models.Data.Settlement.Vehicle;

namespace Models.Data;

public abstract class PlotVehicleData<T> : CompositeData where T : class, IEnumItem
{
	public IPrimitiveData<bool> IsVehicleSpawned { get; }

	public IPrimitiveData<T> Description { get; }

	public IPrimitiveData<bool> IsTrunkOpened { get; }

	public IPrimitiveData<bool> IsTrunkEmpty { get; }

	public IPrimitiveData<bool> HasFreeCargoSlot { get; }

	public IPrimitiveData<bool> HasCargo { get; }

	public BreachEntityData TrunkBreachData { get; }

	protected PlotVehicleData(DatabaseVehicleSlotData<T> data)
	{
	}
}
