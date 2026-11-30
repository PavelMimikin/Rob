using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class ShortData : PrimitiveData<short>
	{
		public ShortData(short minValue, short maxValue, short defaultValue = 0)
			: base((IPrimitiveSerializer<short>)null, (short)0)
		{
		}
	}
}
