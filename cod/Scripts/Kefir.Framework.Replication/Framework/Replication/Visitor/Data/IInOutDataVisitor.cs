using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Provider.Data;

namespace Framework.Replication.Visitor.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IInOutDataVisitor<in TIn, out TOut>
	{
		TOut Visit(IPrimitiveDataProvider dataProvider, TIn arg);

		TOut Visit<T>(ICompositeDataProvider<T> dataProvider, TIn arg) where T : IData;

		TOut Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, TIn arg) where TValue : IData;

		TOut Visit<T>(ISetDataProvider<T> dataProvider, TIn arg);

		TOut Visit<T>(IListDataProvider<T> dataProvider, TIn arg) where T : IData;
	}
}
