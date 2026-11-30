using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class KinematicObjectsControllerEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public KinematicObjectsControllerEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
