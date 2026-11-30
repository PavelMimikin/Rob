using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class BuildingEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public BuildingEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
