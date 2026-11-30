using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	public class BoolData : PrimitiveData<bool>
	{
		public BoolData(bool defaultValue = false)
			: base((IPrimitiveSerializer<bool>)null, false)
		{
		}
	}
}
