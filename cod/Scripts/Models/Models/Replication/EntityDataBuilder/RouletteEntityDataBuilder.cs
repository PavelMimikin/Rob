using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class RouletteEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public RouletteEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
