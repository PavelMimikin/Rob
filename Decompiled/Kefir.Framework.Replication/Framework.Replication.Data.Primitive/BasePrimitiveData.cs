using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.PrimitiveSerializer;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Framework.Replication.Data.Primitive;

public abstract class BasePrimitiveData<T> : IPrimitiveData<T>, IData, IPrimitiveDataProvider where T : notnull
{
	protected readonly IPrimitiveSerializer<T> _serializer;

	protected T? _value;

	[CompilerGenerated]
	private PrimitiveDataProviderChangedHandler? m_Changed;

	public T? Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public abstract bool IsDefault { get; }

	private event PrimitiveDataProviderChangedHandler? Changed
	{
		[CompilerGenerated]
		add
		{
		}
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

	public TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) where TIn : notnull where TOut : notnull
	{
		return default;
	}

	public void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg) where TIn : notnull
	{
	}

	public TOut Visit<TOut>(IOutDataVisitor<TOut> visitor) where TOut : notnull
	{
		return default;
	}
}
