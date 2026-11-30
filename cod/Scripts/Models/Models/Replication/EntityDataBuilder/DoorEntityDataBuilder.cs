using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class DoorEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public DoorEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
