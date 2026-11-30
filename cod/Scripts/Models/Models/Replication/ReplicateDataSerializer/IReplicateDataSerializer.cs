using Framework.Replication.Data;

namespace Models.Replication.ReplicateDataSerializer
{
	public interface IReplicateDataSerializer
	{
		byte[] Get(IData data);

		bool Update(IData data, byte[] bytes);
	}
}
