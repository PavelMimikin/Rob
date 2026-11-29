using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive;

public class ByteArrayData : NullablePrimitiveData<byte[]>
{
	public ByteArrayData(int maxLength)
		: base((IPrimitiveSerializer<byte[]>)null)
	{
	}
}
