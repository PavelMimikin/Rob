using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;

namespace Framework.Rpc.Serializer
{
	public class DoubleSerializer : ISerializer<double>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(double value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out double value)
		{
			value = default(double);
			return false;
		}
	}
}
