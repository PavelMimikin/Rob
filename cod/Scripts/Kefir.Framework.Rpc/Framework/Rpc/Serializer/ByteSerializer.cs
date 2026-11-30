using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	public class ByteSerializer : ISerializer<byte>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(byte value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out byte value)
		{
			value = default(byte);
			return false;
		}
	}
}
