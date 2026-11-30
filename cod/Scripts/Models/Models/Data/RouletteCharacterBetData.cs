using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class RouletteCharacterBetData : LongData
	{
		private const long MaxBetsValue = 1152921504606846975L;

		public RouletteCharacterBetData()
			: base(0L, 0L, 0L)
		{
		}
	}
}
