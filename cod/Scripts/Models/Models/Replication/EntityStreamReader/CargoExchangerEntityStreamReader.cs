using Framework.Replication.Enum;
using Models.References.Cargo;

namespace Models.Replication.EntityStreamReader
{
	public class CargoExchangerEntityStreamReader : LocationEntityStreamReader<LocationCargoExchangerDescription>
	{
		public CargoExchangerEntityStreamReader(ReadOnlyEnum<LocationCargoExchangerDescription> @enum)
			: base((ReadOnlyEnum<LocationCargoExchangerDescription>)null)
		{
		}

		protected override int GetEntityId(LocationCargoExchangerDescription description)
		{
			return 0;
		}
	}
}
