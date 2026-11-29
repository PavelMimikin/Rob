using Models.Models.LocationEventCargoSpawnPoint;

namespace Game.Battle.EntityModel.LocationEventCargo;

public class LocationEventCargoSpawnPointEntityModel : EntityModel
{
	public LocationEventCargoSpawnPointModel ServerModel { get; }

	public LocationEventCargoSpawnPointEntityModel(int id, LocationEventCargoSpawnPointModel serverModel)
		: base(0)
	{
	}
}
