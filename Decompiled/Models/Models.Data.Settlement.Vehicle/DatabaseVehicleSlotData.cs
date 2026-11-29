using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data.Vehicle;

namespace Models.Data.Settlement.Vehicle;

public abstract class DatabaseVehicleSlotData<T> : CompositeData where T : class, IEnumItem
{
	public IPrimitiveData<bool> IsVehicleSpawned { get; }

	public IPrimitiveData<T> Description { get; }

	public VehicleTrunkData TrunkData { get; }

	public BreachEntityData TrunkBreachData { get; }

	protected DatabaseVehicleSlotData(ReadOnlyEnum<T> @enum)
	{
	}
}
