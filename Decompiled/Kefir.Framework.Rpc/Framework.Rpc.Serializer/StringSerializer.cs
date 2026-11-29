using System.Diagnostics.CodeAnalysis;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer;

public class StringSerializer : ISerializer<string>
{
	public void Put(string value, IBinaryWriteStream stream)
	{
	}

	public bool TryGet(IBinaryReadStream stream, [MaybeNullWhen(false)] out string value)
	{
		value = null;
		return false;
	}
}
