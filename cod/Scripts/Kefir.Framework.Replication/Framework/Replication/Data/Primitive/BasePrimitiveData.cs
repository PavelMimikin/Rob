using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.Data.Primitive
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class BasePrimitiveData<T> : IPrimitiveData<T>, IData, IPrimitiveDataProvider
	{
		protected readonly IPrimitiveSerializer<T> _serializer;

		[System.Runtime.CompilerServices.Nullable(2)]
		protected T _value;

		[System.Runtime.CompilerServices.Nullable(2)]
		public T Value
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return default(T);
			}
			[System.Runtime.CompilerServices.NullableContext(2)]
			set
			{
			}
		}

		public abstract bool IsDefault { get; }

		[System.Runtime.CompilerServices.Nullable(2)]
		private event PrimitiveDataProviderChangedHandler Changed
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			add
			{
			}
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			remove
			{
			}
		}

		event PrimitiveDataProviderChangedHandler IPrimitiveDataProvider.Changed
		{
			add
			{
			}
			remove
			{
			}
		}

		protected BasePrimitiveData(IPrimitiveSerializer<T> serializer)
		{
		}

		public abstract void WriteBinary(IBinaryWriteStream stream);

		public abstract bool ReadBinary(IBinaryReadStream stream);

		public abstract void WriteValue(IStream stream);

		public abstract bool TryReadValue(IValue value);

		public TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg)
		{
			return default(TOut);
		}

		public void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg)
		{
		}

		public TOut Visit<TOut>(IOutDataVisitor<TOut> visitor)
		{
			return default(TOut);
		}
	}
}
