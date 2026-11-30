using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class LocationEventCargoEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public LocationEventCargoEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
