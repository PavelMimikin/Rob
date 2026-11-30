using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Value.Stream;

namespace Framework.Replication.Serializer.Stream.Write
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IWriteStreamSerializer
	{
		void Write(IData data, IStream stream);
	}
}
