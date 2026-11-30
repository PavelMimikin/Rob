using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;

namespace Framework.Replication.Serializer.Binary.Write
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IWriteBinarySerializer
	{
		void Write(IData data, IBinaryWriteStream stream);
	}
}
