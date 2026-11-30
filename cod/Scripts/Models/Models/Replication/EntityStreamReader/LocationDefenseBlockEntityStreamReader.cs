using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.Replication.EntityStreamReader
{
	public class LocationDefenseBlockEntityStreamReader : LocationEntityStreamReader<LocationDefenseBlockDescription>
	{
		public LocationDefenseBlockEntityStreamReader(ReadOnlyEnum<LocationDefenseBlockDescription> @enum)
			: base((ReadOnlyEnum<LocationDefenseBlockDescription>)null)
		{
		}

		protected override int GetEntityId(LocationDefenseBlockDescription description)
		{
			return 0;
		}
	}
}
