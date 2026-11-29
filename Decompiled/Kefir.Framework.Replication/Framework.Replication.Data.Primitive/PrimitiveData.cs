using System;
using Framework.Core.BinaryStream;
using Framework.Replication.PrimitiveSerializer;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.Data.Primitive;

public class PrimitiveData<T> : BasePrimitiveData<T> where T : struct, IEquatable<T>
{
	private readonly T _defaultValue;

	public override bool IsDefault => false;

	public PrimitiveData(IPrimitiveSerializer<T> serializer, T defaultValue = default(T))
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
