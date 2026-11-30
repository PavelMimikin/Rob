using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class BoolPrimitiveSerializer : IPrimitiveSerializer<bool>
	{
		public void WriteBinary(bool value, IBinaryWriteStream stream)
		{
		}

		public bool TryReadBinary(IBinaryReadStream stream, out bool value)
		{
			value = default(bool);
			return false;
		}

		public void WriteValue(bool value, IStream stream)
		{
		}

		public bool TryReadValue(IValue rawValue, out bool value)
		{
			value = default(bool);
			return false;
		}
	}
}
