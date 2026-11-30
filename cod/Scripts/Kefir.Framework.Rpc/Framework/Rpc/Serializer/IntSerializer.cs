using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	public class IntSerializer : ISerializer<int>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(int value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out int value)
		{
			value = default(int);
			return false;
		}
	}
}
