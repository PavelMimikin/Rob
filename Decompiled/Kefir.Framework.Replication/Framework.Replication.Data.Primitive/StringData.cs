using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive;

public class StringData : NullablePrimitiveData<string>
{
	public StringData(int maxLength)
		: base((IPrimitiveSerializer<string>)null)
	{
	}
}
