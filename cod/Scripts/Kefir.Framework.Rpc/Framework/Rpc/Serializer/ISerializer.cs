using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface ISerializer<T>
	{
		void Put(T value, IBinaryWriteStream stream);

		bool TryGet(IBinaryReadStream stream, [MaybeNullWhen(false)] out T value);
	}
}
