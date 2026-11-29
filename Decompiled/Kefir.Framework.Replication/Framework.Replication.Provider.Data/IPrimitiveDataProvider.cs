using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.Provider.Data;

public interface IPrimitiveDataProvider
{
	bool IsDefault { get; }

	event PrimitiveDataProviderChangedHandler Changed;

	void WriteBinary(IBinaryWriteStream stream);

	bool ReadBinary(IBinaryReadStream stream);

	void WriteValue(IStream stream);

	bool TryReadValue(IValue value);
}
