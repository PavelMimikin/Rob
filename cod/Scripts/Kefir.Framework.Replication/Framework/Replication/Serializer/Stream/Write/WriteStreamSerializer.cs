using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;
using Framework.Value.Stream;

namespace Framework.Replication.Serializer.Stream.Write
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class WriteStreamSerializer : IOutDataVisitor<int>, IInDataVisitor<IStream>, IWriteStreamSerializer
	{
		private readonly List<int> _flags;

		private int _cursor;

		public void Write(IData data, IStream stream)
		{
		}

		int IOutDataVisitor<int>.Visit(IPrimitiveDataProvider dataProvider)
		{
			return 0;
		}

		int IOutDataVisitor<int>.Visit<T>(ICompositeDataProvider<T> dataProvider)
		{
			return 0;
		}

		int IOutDataVisitor<int>.Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider)
		{
			return 0;
		}

		int IOutDataVisitor<int>.Visit<T>(ISetDataProvider<T> dataProvider)
		{
			return 0;
		}

		int IOutDataVisitor<int>.Visit<T>(IListDataProvider<T> dataProvider)
		{
			return 0;
		}

		void IInDataVisitor<IStream>.Visit(IPrimitiveDataProvider dataProvider, IStream stream)
		{
		}

		void IInDataVisitor<IStream>.Visit<T>(ICompositeDataProvider<T> dataProvider, IStream stream)
		{
		}

		void IInDataVisitor<IStream>.Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, IStream stream)
		{
		}

		void IInDataVisitor<IStream>.Visit<T>(ISetDataProvider<T> dataProvider, IStream stream)
		{
		}

		void IInDataVisitor<IStream>.Visit<T>(IListDataProvider<T> dataProvider, IStream stream)
		{
		}

		private void WriteItem<T>(T data, IStream stream) where T : IData
		{
		}
	}
}
