using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class LocationDefenseBlockPrivateEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public LocationDefenseBlockPrivateEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
