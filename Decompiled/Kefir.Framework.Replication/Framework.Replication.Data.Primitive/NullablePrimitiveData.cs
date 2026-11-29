using Framework.Core.BinaryStream;
using Framework.Replication.PrimitiveSerializer;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.Data.Primitive;

public class NullablePrimitiveData<T> : BasePrimitiveData<T> where T : class
{
	public override bool IsDefault => false;

	public NullablePrimitiveData(IPrimitiveSerializer<T> serializer)
		: base((IPrimitiveSerializer<T>)null)
	{
	}

	public override void WriteBinary(IBinaryWriteStream stream)
	{
	}

	public override bool ReadBinary(IBinaryReadStream stream)
	{
		return false;
	}

	public override void WriteValue(IStream stream)
	{
	}

	public override bool TryReadValue(IValue rawValue)
	{
		return false;
	}
}
