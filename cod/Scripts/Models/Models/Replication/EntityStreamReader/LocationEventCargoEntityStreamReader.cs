using Framework.Replication.Enum;
using Models.References.Cargo;

namespace Models.Replication.EntityStreamReader
{
	public class LocationEventCargoEntityStreamReader : LocationEntityStreamReader<LocationEventCargoSpawnPointDescription>
	{
		public LocationEventCargoEntityStreamReader(ReadOnlyEnum<LocationEventCargoSpawnPointDescription> @enum)
			: base((ReadOnlyEnum<LocationEventCargoSpawnPointDescription>)null)
		{
		}

		protected override int GetEntityId(LocationEventCargoSpawnPointDescription description)
		{
			return 0;
		}
	}
}
