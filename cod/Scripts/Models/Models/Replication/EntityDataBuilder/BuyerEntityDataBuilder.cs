using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class BuyerEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public BuyerEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
