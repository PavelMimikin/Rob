using System;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.PrimitiveSerializer;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.Data.Primitive
{
	public class PrimitiveData<T> : BasePrimitiveData<T> where T : struct, IEquatable<T>
	{
		private readonly T _defaultValue;

		public override bool IsDefault
		{
			get
			{
				return false;
			}
		}

		public PrimitiveData([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] IPrimitiveSerializer<T> serializer, T defaultValue = default(T))
			: base((IPrimitiveSerializer<T>)null)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override void WriteBinary(IBinaryWriteStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override bool ReadBinary(IBinaryReadStream stream)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override void WriteValue(IStream stream)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override bool TryReadValue(IValue rawValue)
		{
			return false;
		}
	}
}
