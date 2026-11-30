using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class HoldingCellEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public HoldingCellEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
