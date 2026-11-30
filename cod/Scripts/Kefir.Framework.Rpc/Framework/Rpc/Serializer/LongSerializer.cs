using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	public class LongSerializer : ISerializer<long>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(long value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out long value)
		{
			value = default(long);
			return false;
		}
	}
}
