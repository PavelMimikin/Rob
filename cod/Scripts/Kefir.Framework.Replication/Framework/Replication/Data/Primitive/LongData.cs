using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class LongData : PrimitiveData<long>
	{
		public LongData(long minValue, long maxValue, long defaultValue = 0L)
			: base((IPrimitiveSerializer<long>)null, 0L)
		{
		}
	}
}
