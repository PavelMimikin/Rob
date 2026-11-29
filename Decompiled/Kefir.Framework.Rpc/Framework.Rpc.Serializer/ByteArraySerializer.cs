using System.Diagnostics.CodeAnalysis;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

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
