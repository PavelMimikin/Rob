using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;
using Framework.Value.Values;

namespace Framework.Replication.Serializer.Value.Read
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class ReadValueSerializer : IInOutDataVisitor<IValue, bool>, IReadValueSerializer
	{
		public bool Read(IData data, IValue value)
		{
			return false;
		}

		bool IInOutDataVisitor<IValue, bool>.Visit(IPrimitiveDataProvider dataProvider, IValue value)
		{
			return false;
		}

		bool IInOutDataVisitor<IValue, bool>.Visit<T>(ICompositeDataProvider<T> dataProvider, IValue value)
		{
			return false;
		}

		bool IInOutDataVisitor<IValue, bool>.Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, IValue value)
		{
			return false;
		}

		bool IInOutDataVisitor<IValue, bool>.Visit<T>(ISetDataProvider<T> dataProvider, IValue value)
		{
			return false;
		}

		bool IInOutDataVisitor<IValue, bool>.Visit<T>(IListDataProvider<T> dataProvider, IValue value)
		{
			return false;
		}
	}
}
