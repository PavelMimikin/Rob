using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.Clock;
using Framework.Replication.DataObserver;
using Framework.Replication.Provider.Data;
using Framework.Replication.Provider.DataObserver;
using Framework.Replication.Provider.DataObserver.Dictionary;
using Framework.Replication.Provider.DataObserver.Set;
using Framework.Replication.Visitor.DataObserver;

namespace Framework.Replication.Serializer.Binary.Diff
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class DiffBinarySerializer : IInDataObserverVisitor<DiffBinaryContext>, IDiffBinarySerializer
	{
		private readonly IReplicationClock _clock;

		public DiffBinarySerializer(IReplicationClock clock)
		{
		}

		public bool Diff(IDataObserverNode observer, IBinaryWriteStream stream, int sinceTick)
		{
			return false;
		}

		void IInDataObserverVisitor<DiffBinaryContext>.Visit(IPrimitiveDataProvider dataProvider, DiffBinaryContext context)
		{
		}

		void IInDataObserverVisitor<DiffBinaryContext>.Visit(ICompositeDataObserverProvider dataProvider, DiffBinaryContext context)
		{
		}

		void IInDataObserverVisitor<DiffBinaryContext>.Visit<TKey>(IDictionaryDataObserverProvider<TKey> dataProvider, DiffBinaryContext context)
		{
		}

		void IInDataObserverVisitor<DiffBinaryContext>.Visit<T>(ISetDataObserverProvider<T> dataProvider, DiffBinaryContext context)
		{
		}

		void IInDataObserverVisitor<DiffBinaryContext>.Visit(IListDataObserverProvider dataProvider, DiffBinaryContext context)
		{
		}

		private static void WriteRemovedCount(int count, int capacity, IBinaryWriteStream stream)
		{
		}
	}
}
