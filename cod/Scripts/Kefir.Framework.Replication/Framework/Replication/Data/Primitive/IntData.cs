using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class IntData : PrimitiveData<int>
	{
		public IntData(int minValue, int maxValue, int defaultValue = 0)
			: base((IPrimitiveSerializer<int>)null, 0)
		{
		}
	}
}
