using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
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
}
