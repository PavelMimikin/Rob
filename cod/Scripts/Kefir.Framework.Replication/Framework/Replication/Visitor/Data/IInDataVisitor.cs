using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Provider.Data;

namespace Framework.Replication.Visitor.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IInDataVisitor<in TIn>
	{
		void Visit(IPrimitiveDataProvider dataProvider, TIn arg);

		void Visit<T>(ICompositeDataProvider<T> dataProvider, TIn arg) where T : IData;

		void Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, TIn arg) where TValue : IData;

		void Visit<T>(ISetDataProvider<T> dataProvider, TIn arg);

		void Visit<T>(IListDataProvider<T> dataProvider, TIn arg) where T : IData;
	}
}
