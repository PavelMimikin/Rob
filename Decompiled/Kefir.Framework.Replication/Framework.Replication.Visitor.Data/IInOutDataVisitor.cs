using Framework.Replication.Data;
using Framework.Replication.Provider.Data;

namespace Framework.Replication.Visitor.Data;

public interface IInOutDataVisitor<in TIn, out TOut> where TIn : notnull where TOut : notnull
{
	TOut Visit(IPrimitiveDataProvider dataProvider, TIn arg);

	TOut Visit<T>(ICompositeDataProvider<T> dataProvider, TIn arg) where T : notnull, IData;

	TOut Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, TIn arg) where TKey : notnull where TValue : notnull, IData;

	TOut Visit<T>(ISetDataProvider<T> dataProvider, TIn arg) where T : notnull;

	TOut Visit<T>(IListDataProvider<T> dataProvider, TIn arg) where T : notnull, IData;
}
