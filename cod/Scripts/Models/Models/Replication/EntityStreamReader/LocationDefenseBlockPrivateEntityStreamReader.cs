using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.Replication.EntityStreamReader
{
	public class LocationDefenseBlockPrivateEntityStreamReader : LocationEntityStreamReader<LocationDefenseBlockDescription>
	{
		public LocationDefenseBlockPrivateEntityStreamReader(ReadOnlyEnum<LocationDefenseBlockDescription> @enum)
			: base((ReadOnlyEnum<LocationDefenseBlockDescription>)null)
		{
		}

		protected override int GetEntityId(LocationDefenseBlockDescription description)
		{
			return 0;
		}
	}
}
