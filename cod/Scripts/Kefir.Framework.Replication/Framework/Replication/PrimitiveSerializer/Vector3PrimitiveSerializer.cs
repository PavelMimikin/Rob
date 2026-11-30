using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Vector3PrimitiveSerializer : IPrimitiveSerializer<Vector3>
	{
		public void WriteBinary(Vector3 value, IBinaryWriteStream stream)
		{
		}

		public bool TryReadBinary(IBinaryReadStream stream, out Vector3 value)
		{
			value = default(Vector3);
			return false;
		}

		public void WriteValue(Vector3 value, IStream stream)
		{
		}

		public bool TryReadValue(IValue rawValue, out Vector3 value)
		{
			value = default(Vector3);
			return false;
		}
	}
}
