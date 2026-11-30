using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class FloatData : PrimitiveData<float>
	{
		public FloatData(float defaultValue = 0f)
			: base((IPrimitiveSerializer<float>)null, 0f)
		{
		}
	}
}
