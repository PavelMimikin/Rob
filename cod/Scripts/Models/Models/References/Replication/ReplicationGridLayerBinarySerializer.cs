using Framework.Core.BinaryStream;

namespace Models.References.Replication
{
	public static class ReplicationGridLayerBinarySerializer
	{
		public static void WriteReplicationGridLayer(this IBinaryWriteStream stream, ReplicationGridLayer value)
		{
		}

		public static bool TryReadReplicationGridLayer(this IBinaryReadStream stream, out ReplicationGridLayer value)
		{
			value = default(ReplicationGridLayer);
			return false;
		}
	}
}
