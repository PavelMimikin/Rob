using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	public class FloatSerializer : ISerializer<float>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(float value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out float value)
		{
			value = default(float);
			return false;
		}
	}
}
