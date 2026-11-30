using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;

namespace Framework.Replication.Serializer.Binary.Read
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IReadBinarySerializer
	{
		bool Read(IData data, IBinaryReadStream stream);
	}
}
