using Framework.Replication.Enum;
using Models.References.Door;

namespace Models.Replication.EntityStreamReader
{
	public class DoorEntityStreamReader : LocationEntityStreamReader<LocationDoorDescription>
	{
		public DoorEntityStreamReader(ReadOnlyEnum<LocationDoorDescription> @enum)
			: base((ReadOnlyEnum<LocationDoorDescription>)null)
		{
		}

		protected override int GetEntityId(LocationDoorDescription description)
		{
			return 0;
		}
	}
}
