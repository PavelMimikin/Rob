using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class LocationDefenseBlockEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public LocationDefenseBlockEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
