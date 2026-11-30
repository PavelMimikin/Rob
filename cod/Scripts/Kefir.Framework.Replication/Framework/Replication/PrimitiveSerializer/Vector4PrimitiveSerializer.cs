using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Vector4PrimitiveSerializer : IPrimitiveSerializer<Vector4>
	{
		public void WriteBinary(Vector4 value, IBinaryWriteStream stream)
		{
		}

		public bool TryReadBinary(IBinaryReadStream stream, out Vector4 value)
		{
			value = default(Vector4);
			return false;
		}

		public void WriteValue(Vector4 value, IStream stream)
		{
		}

		public bool TryReadValue(IValue rawValue, out Vector4 value)
		{
			value = default(Vector4);
			return false;
		}
	}
}
