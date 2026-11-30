using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class DoubleData : PrimitiveData<double>
	{
		public DoubleData(double defaultValue = 0.0)
			: base((IPrimitiveSerializer<double>)null, 0.0)
		{
		}
	}
}
