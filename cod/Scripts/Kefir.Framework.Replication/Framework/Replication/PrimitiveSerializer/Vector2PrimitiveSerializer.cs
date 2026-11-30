using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Vector2PrimitiveSerializer : IPrimitiveSerializer<Vector2>
	{
		public void WriteBinary(Vector2 value, IBinaryWriteStream stream)
		{
		}

		public bool TryReadBinary(IBinaryReadStream stream, out Vector2 value)
		{
			value = default(Vector2);
			return false;
		}

		public void WriteValue(Vector2 value, IStream stream)
		{
		}

		public bool TryReadValue(IValue rawValue, out Vector2 value)
		{
			value = default(Vector2);
			return false;
		}
	}
}
