using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ByteArraySerializer : ISerializer<byte[]>
	{
		public void Put(byte[] value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, [MaybeNullWhen(false)] out byte[] value)
		{
			value = null;
			return false;
		}
	}
}
