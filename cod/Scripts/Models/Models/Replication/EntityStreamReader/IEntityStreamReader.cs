using Framework.Core.BinaryStream;

namespace Models.Replication.EntityStreamReader
{
	public interface IEntityStreamReader
	{
		bool TryReadWithParams(IBinaryReadStream stream, out int entityId);

		bool TryReadWithoutParams(IBinaryReadStream stream, out int entityId);
	}
}
