using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Serializer.Binary.Read
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class UpdateBinarySerializer : IInOutDataVisitor<IBinaryReadStream, bool>, IReadBinarySerializer
	{
		public bool Read(IData data, IBinaryReadStream stream)
		{
			return false;
		}

		bool IInOutDataVisitor<IBinaryReadStream, bool>.Visit(IPrimitiveDataProvider dataProvider, IBinaryReadStream stream)
		{
			return false;
		}

		bool IInOutDataVisitor<IBinaryReadStream, bool>.Visit<T>(ICompositeDataProvider<T> dataProvider, IBinaryReadStream stream)
		{
			return false;
		}

		bool IInOutDataVisitor<IBinaryReadStream, bool>.Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, IBinaryReadStream stream)
		{
			return false;
		}

		bool IInOutDataVisitor<IBinaryReadStream, bool>.Visit<T>(ISetDataProvider<T> dataProvider, IBinaryReadStream stream)
		{
			return false;
		}

		bool IInOutDataVisitor<IBinaryReadStream, bool>.Visit<T>(IListDataProvider<T> dataProvider, IBinaryReadStream stream)
		{
			return false;
		}

		private static bool TryReadKeptCount(IBinaryReadStream stream, int count, out int keptCount)
		{
			keptCount = default(int);
			return false;
		}

		private static bool TryReadRemovedCount(IBinaryReadStream stream, int capacity, out int count)
		{
			count = default(int);
			return false;
		}
	}
}
