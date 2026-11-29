using Framework.Replication.Data;
using Framework.Replication.Provider.Data;

namespace Framework.Replication.Visitor.Data;

public interface IOutDataVisitor<out TOut> where TOut : notnull
{
	TOut Visit(IPrimitiveDataProvider dataProvider);

	TOut Visit<T>(ICompositeDataProvider<T> dataProvider) where T : notnull, IData;

	TOut Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider) where TKey : notnull where TValue : notnull, IData;

	TOut Visit<T>(ISetDataProvider<T> dataProvider) where T : notnull;

	TOut Visit<T>(IListDataProvider<T> dataProvider) where T : notnull, IData;
}
