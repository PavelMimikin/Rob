using Framework.Core.BinaryStream;

namespace Models.Replication.Serializer
{
	public static class InputsBufferTimesSerializer
	{
		public static void WriteCount(IBinaryWriteStream stream, int count)
		{
		}

		public static void WriteInputBufferTime(IBinaryWriteStream stream, long inputTickIndex, int inputBufferTime)
		{
		}

		public static bool TryReadCount(IBinaryReadStream stream, out int count)
		{
			count = default(int);
			return false;
		}

		public static bool TryReadInputBufferTime(IBinaryReadStream stream, out long inputTickIndex, out int inputBufferTime)
		{
			inputTickIndex = default(long);
			inputBufferTime = default(int);
			return false;
		}
	}
}
