using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Provider.Data;

namespace Framework.Replication.Visitor.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IOutDataVisitor<out TOut>
	{
		TOut Visit(IPrimitiveDataProvider dataProvider);

		TOut Visit<T>(ICompositeDataProvider<T> dataProvider) where T : IData;

		TOut Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider) where TValue : IData;

		TOut Visit<T>(ISetDataProvider<T> dataProvider);

		TOut Visit<T>(IListDataProvider<T> dataProvider) where T : IData;
	}
}
