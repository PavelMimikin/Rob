using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class ContainerEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public ContainerEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
