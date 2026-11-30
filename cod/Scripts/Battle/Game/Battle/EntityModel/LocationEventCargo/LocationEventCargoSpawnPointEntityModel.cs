using System.Runtime.CompilerServices;
using Models.Models.LocationEventCargoSpawnPoint;

namespace Game.Battle.EntityModel.LocationEventCargo
{
	public class LocationEventCargoSpawnPointEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly LocationEventCargoSpawnPointModel _003CServerModel_003Ek__BackingField;

		public LocationEventCargoSpawnPointModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public LocationEventCargoSpawnPointEntityModel(int id, LocationEventCargoSpawnPointModel serverModel)
			: base(0)
		{
		}
	}
}
