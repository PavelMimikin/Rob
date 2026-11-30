using Framework.Replication.Enum;
using Models.References.LocationReplicationGroup;

namespace Models.Replication.EntityStreamReader
{
	public class LocationReplicationGroupEntityStreamReader : LocationEntityStreamReader<LocationReplicationGroupDescription>
	{
		public LocationReplicationGroupEntityStreamReader(ReadOnlyEnum<LocationReplicationGroupDescription> @enum)
			: base((ReadOnlyEnum<LocationReplicationGroupDescription>)null)
		{
		}

		protected override int GetEntityId(LocationReplicationGroupDescription description)
		{
			return 0;
		}
	}
}
