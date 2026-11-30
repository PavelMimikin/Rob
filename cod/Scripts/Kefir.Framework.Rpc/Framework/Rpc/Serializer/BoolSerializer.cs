using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	public class BoolSerializer : ISerializer<bool>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(bool value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out bool value)
		{
			value = default(bool);
			return false;
		}
	}
}
