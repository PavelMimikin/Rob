using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class LongPrimitiveSerializer : BoundedPrimitiveSerializer<long>
	{
		public LongPrimitiveSerializer(long minValue, long maxValue)
			: base(0L, 0L)
		{
		}

		public override void WriteBinary(long value, IBinaryWriteStream stream)
		{
		}

		public override bool TryReadBinary(IBinaryReadStream stream, out long value)
		{
			value = default(long);
			return false;
		}

		public override void WriteValue(long value, IStream stream)
		{
		}

		public override bool TryReadValue(IValue rawValue, out long value)
		{
			value = default(long);
			return false;
		}
	}
}
