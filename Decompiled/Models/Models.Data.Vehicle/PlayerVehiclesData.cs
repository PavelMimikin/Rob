using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Data.Vehicle;

public class PlayerVehiclesData : CompositeData
{
	public SetData<CarDescription> OwnedCars { get; }

	public SetData<HelicopterDescription> OwnedHelicopters { get; }

	public ReferenceMapData<CarSlotDescription, IPrimitiveData<CarDescription>> SelectedCars { get; }

	public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData<HelicopterDescription>> SelectedHelicopters { get; }
}
