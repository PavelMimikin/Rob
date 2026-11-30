using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class FloatPrimitiveSerializer : IPrimitiveSerializer<float>
	{
		public void WriteBinary(float value, IBinaryWriteStream stream)
		{
		}

		public bool TryReadBinary(IBinaryReadStream stream, out float value)
		{
			value = default(float);
			return false;
		}

		public void WriteValue(float value, IStream stream)
		{
		}

		public bool TryReadValue(IValue rawValue, out float value)
		{
			value = default(float);
			return false;
		}
	}
}
