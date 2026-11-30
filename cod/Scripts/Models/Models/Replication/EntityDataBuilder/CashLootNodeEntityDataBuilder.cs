using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class CashLootNodeEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public CashLootNodeEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
