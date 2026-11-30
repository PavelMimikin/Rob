using Framework.Replication.Enum;
using Models.References.Roulette;

namespace Models.Replication.EntityStreamReader
{
	public class RouletteEntityStreamReader : LocationEntityStreamReader<LocationRouletteDescription>
	{
		public RouletteEntityStreamReader(ReadOnlyEnum<LocationRouletteDescription> @enum)
			: base((ReadOnlyEnum<LocationRouletteDescription>)null)
		{
		}

		protected override int GetEntityId(LocationRouletteDescription description)
		{
			return 0;
		}
	}
}
