using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class BoundedPrimitiveSerializer<T> : IPrimitiveSerializer<T>
	{
		protected readonly T _minValue;

		protected readonly T _maxValue;

		protected BoundedPrimitiveSerializer(T minValue, T maxValue)
		{
		}

		public abstract void WriteBinary(T value, IBinaryWriteStream stream);

		public abstract bool TryReadBinary(IBinaryReadStream stream, out T value);

		public abstract void WriteValue(T value, IStream stream);

		public abstract bool TryReadValue(IValue rawValue, out T value);
	}
}
