using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Data;

public class CharacterSpawnedVehicleData : CompositeData
{
	public IPrimitiveData<CarDescription> Car { get; }

	public IPrimitiveData<HelicopterDescription> Helicopter { get; }

	public IPrimitiveData<bool> IsRented { get; }
}
