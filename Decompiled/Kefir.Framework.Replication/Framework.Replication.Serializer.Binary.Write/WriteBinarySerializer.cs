using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Serializer.Binary.Write;

public class WriteBinarySerializer : IInDataVisitor<IBinaryWriteStream>, IWriteBinarySerializer
{
	public void Write(IData data, IBinaryWriteStream stream)
	{
	}

	void IInDataVisitor<IBinaryWriteStream>.Visit(IPrimitiveDataProvider dataProvider, IBinaryWriteStream stream)
	{
	}

	void IInDataVisitor<IBinaryWriteStream>.Visit<T>(ICompositeDataProvider<T> dataProvider, IBinaryWriteStream stream)
	{
	}

	void IInDataVisitor<IBinaryWriteStream>.Visit<TKey, TValue>(IDictionaryDataProvider<TKey, TValue> dataProvider, IBinaryWriteStream stream)
	{
	}

	void IInDataVisitor<IBinaryWriteStream>.Visit<T>(ISetDataProvider<T> dataProvider, IBinaryWriteStream stream)
	{
	}

	void IInDataVisitor<IBinaryWriteStream>.Visit<T>(IListDataProvider<T> dataProvider, IBinaryWriteStream stream)
	{
	}
}
