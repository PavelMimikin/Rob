using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Cargo;

namespace Models.Models.LocationEventDataModel
{
	public interface IRobberLocationEventModels
	{
		IPrimitiveModel<LocationEventDescription> EventModel { get; }

		IPrimitiveModel<long> StartTsModel { get; }

		IPrimitiveModel<LocationEventCargoSpawnPointDescription> CargoModel { get; }

		IPrimitiveModel<int> ContainerEntity { get; }

		bool IsActiveEventContainer(int entityId, long nowTs);
	}
}
