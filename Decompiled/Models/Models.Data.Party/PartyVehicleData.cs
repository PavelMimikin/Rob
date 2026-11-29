using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;
using Models.References.Vehicle;

namespace Models.Data.Party;

public class PartyVehicleData : CompositeData
{
	public IPrimitiveData<int> EntityId { get; }

	public IPrimitiveData<VehicleTypeDescription> Type { get; }

	public IPrimitiveData<int> X { get; }

	public IPrimitiveData<int> Z { get; }

	public PartyVehicleData(LocationBoundsModel locationBoundsModel)
	{
	}
}
