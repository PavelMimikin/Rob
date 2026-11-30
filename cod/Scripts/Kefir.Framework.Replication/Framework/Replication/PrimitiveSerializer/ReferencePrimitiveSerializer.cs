using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.PrimitiveSerializer
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ReferencePrimitiveSerializer<T> : IPrimitiveSerializer<T> where T : class, IEnumItem
	{
		private readonly IEnum<T> _enum;

		public ReferencePrimitiveSerializer(IEnum<T> @enum)
		{
		}

		public void WriteBinary(T value, IBinaryWriteStream stream)
		{
		}

		public bool TryReadBinary(IBinaryReadStream stream, [MaybeNullWhen(false)] out T value)
		{
			value = null;
			return false;
		}

		public void WriteValue(T value, IStream stream)
		{
		}

		public bool TryReadValue(IValue rawValue, [MaybeNullWhen(false)] out T value)
		{
			value = null;
			return false;
		}
	}
}
