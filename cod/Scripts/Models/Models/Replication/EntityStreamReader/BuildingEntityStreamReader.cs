using Framework.Replication.Enum;
using Models.References.Building;

namespace Models.Replication.EntityStreamReader
{
	public class BuildingEntityStreamReader : LocationEntityStreamReader<LocationBuildingDescription>
	{
		public BuildingEntityStreamReader(ReadOnlyEnum<LocationBuildingDescription> @enum)
			: base((ReadOnlyEnum<LocationBuildingDescription>)null)
		{
		}

		protected override int GetEntityId(LocationBuildingDescription description)
		{
			return 0;
		}
	}
}
