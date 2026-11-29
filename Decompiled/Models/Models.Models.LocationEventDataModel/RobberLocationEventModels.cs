using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Cargo;

namespace Models.Models.LocationEventDataModel;

public class RobberLocationEventModels : IRobberLocationEventModels
{
	public IPrimitiveModel<LocationEventDescription> EventModel { get; }

	public IPrimitiveModel<long> StartTsModel { get; }

	public IPrimitiveModel<LocationEventCargoSpawnPointDescription> CargoModel { get; }

	public IPrimitiveModel<int> ContainerEntity { get; }

	public RobberLocationEventModels(LocationEventData data)
	{
	}

	public bool IsActiveEventContainer(int entityId, long nowTs)
	{
		return false;
	}
}
