using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;
using Models.References.Vehicle;

namespace Models.Data.Vehicle;

public class MapVehicleData : CompositeData
{
	public IPrimitiveData<int> X { get; }

	public IPrimitiveData<int> Z { get; }

	public BattleEntityIdData EntityId { get; }

	public IPrimitiveData<VehicleTypeDescription> VehicleSpawnedType { get; }

	public MapVehicleData(LocationBoundsModel locationBoundsModel)
	{
	}
}
