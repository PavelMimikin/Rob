using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class DoublePrimitiveSerializer : IPrimitiveSerializer<double>
	{
		public void WriteBinary(double value, IBinaryWriteStream stream)
		{
		}

		public bool TryReadBinary(IBinaryReadStream stream, out double value)
		{
			value = default(double);
			return false;
		}

		public void WriteValue(double value, IStream stream)
		{
		}

		public bool TryReadValue(IValue rawValue, out double value)
		{
			value = default(double);
			return false;
		}
	}
}
