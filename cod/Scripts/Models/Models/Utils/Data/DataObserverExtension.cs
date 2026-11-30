using Framework.Core.BinaryStream;
using Framework.Replication.Clock;
using Framework.Replication.DataObserver;
using Framework.Replication.Serializer.Binary.Diff;

namespace Models.Utils.Data
{
	public static class DataObserverExtension
	{
		private static readonly IPooledBinaryWriteStream _writeStream;

		public static bool IsChanged(this IDataObserver dataObserver, int sinceTick)
		{
			return false;
		}

		public static bool IsChanged(this IDataObserver dataObserver, IReplicationClock replicationClock)
		{
			return false;
		}

		public static bool Diff(this IDiffBinarySerializer serializer, IDataObserver observer, IBinaryWriteStream stream, IReplicationClock replicationClock)
		{
			return false;
		}

		public static byte[] ToBytes(this IDiffBinarySerializer serializer, IDataObserver observer, IReplicationClock replicationClock)
		{
			return null;
		}
	}
}
