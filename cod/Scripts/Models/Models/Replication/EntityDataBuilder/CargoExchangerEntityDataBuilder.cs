using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class CargoExchangerEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public CargoExchangerEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
