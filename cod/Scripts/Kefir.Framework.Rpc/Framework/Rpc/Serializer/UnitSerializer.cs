using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Core.Unit;

namespace Framework.Rpc.Serializer
{
	public class UnitSerializer : ISerializer<Unit>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public void Put(Unit value, IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryGet(IBinaryReadStream stream, out Unit value)
		{
			value = default(Unit);
			return false;
		}
	}
}
