using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class SequencePrimitiveSerializer<T> : IPrimitiveSerializer<T>
	{
		protected readonly int _maxLength;

		protected SequencePrimitiveSerializer(int maxLength)
		{
		}

		public abstract void WriteBinary(T value, IBinaryWriteStream stream);

		public abstract bool TryReadBinary(IBinaryReadStream stream, [MaybeNullWhen(false)] out T value);

		public abstract void WriteValue(T value, IStream stream);

		public abstract bool TryReadValue(IValue rawValue, [MaybeNullWhen(false)] out T value);
	}
}
