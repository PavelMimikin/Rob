using System.Diagnostics.CodeAnalysis;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer;

public interface IPrimitiveSerializer<T> where T : notnull
{
	void WriteBinary(T value, IBinaryWriteStream stream);

	bool TryReadBinary(IBinaryReadStream stream, [MaybeNullWhen(false)] out T value);

	void WriteValue(T value, IStream stream);

	bool TryReadValue(IValue rawValue, [MaybeNullWhen(false)] out T value);
}
