using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class PublicIdData : LongData
	{
		public const long DefaultValue = 0L;

		public PublicIdData()
			: base(0L, 0L, 0L)
		{
		}
	}
}
