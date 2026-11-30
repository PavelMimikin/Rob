using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	public class ShortSerializer : ISerializer<short>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(short value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out short value)
		{
			value = default(short);
			return false;
		}
	}
}
