using Framework.Replication.Data;
using Framework.Replication.Provider.Data;

namespace Framework.Replication.Visitor.Data;

public interface IInDataVisitor<in TIn> where TIn : notnull
{
	void Visit(IPrimitiveDataProvider dataProvider, TIn arg);

	void Visit<T>(ICompositeDataProvider<T> dataProvider, TIn arg) where T : notnull, IData;

	void Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, TIn arg) where TKey : notnull where TValue : notnull, IData;

	void Visit<T>(ISetDataProvider<T> dataProvider, TIn arg) where T : notnull;

	void Visit<T>(IListDataProvider<T> dataProvider, TIn arg) where T : notnull, IData;
}
