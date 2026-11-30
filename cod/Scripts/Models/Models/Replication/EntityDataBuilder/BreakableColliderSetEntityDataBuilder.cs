using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class BreakableColliderSetEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public BreakableColliderSetEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
