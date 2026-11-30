using Framework.Core.BinaryStream;

namespace Models.Replication.Serializer
{
	public static class BattlePacketsSerializer
	{
		public static void WriteInitPacketParams(IBinaryWriteStream stream, long serverTickStartTs, long realTs, long tickIndex)
		{
		}

		public static bool TryReadInitPacketParams(IBinaryReadStream stream, out long serverTickStartTs, out long realTs, out long tickIndex)
		{
			serverTickStartTs = default(long);
			realTs = default(long);
			tickIndex = default(long);
			return false;
		}

		public static void WriteDiffPacketParams(IBinaryWriteStream stream, long realTs, long fromTickIndex, long tickIndex)
		{
		}

		public static bool TryReadDiffPacketParams(IBinaryReadStream stream, out long realTs, out long fromTickIndex, out long tickIndex)
		{
			realTs = default(long);
			fromTickIndex = default(long);
			tickIndex = default(long);
			return false;
		}

		public static void WriteWholePacketParams(IBinaryWriteStream stream, long realTs, long tickIndex)
		{
		}

		public static bool TryReadWholePacketParams(IBinaryReadStream stream, out long realTs, out long tickIndex)
		{
			realTs = default(long);
			tickIndex = default(long);
			return false;
		}
	}
}
