using System.Diagnostics.CodeAnalysis;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public interface ISerializer<T> where T : notnull
{
	void Put(T value, IBinaryWriteStream stream);

	bool TryGet(IBinaryReadStream stream, [MaybeNullWhen(false)] out T value);
}
