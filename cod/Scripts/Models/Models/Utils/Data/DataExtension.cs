using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;

namespace Models.Utils.Data
{
	public static class DataExtension
	{
		private static readonly IWriteBinarySerializer _writeBinarySerializer;

		private static readonly IReadBinarySerializer _readBinarySerializer;

		private static readonly IReadBinarySerializer _updateBinarySerializer;

		private static readonly IPooledBinaryWriteStream _writeStream;

		public static void Write(this IData data, IBinaryWriteStream writeStream)
		{
		}

		public static byte[] ToBytes(this IData data)
		{
			return null;
		}

		public static bool TryReadWhole(this IData data, IBinaryReadStream stream)
		{
			return false;
		}

		public static bool TryReadDiff(this IData data, IBinaryReadStream stream)
		{
			return false;
		}

		public static bool TryFromBytes(this IData data, byte[] bytes)
		{
			return false;
		}

		public static bool TryUpdateBytes(this IData data, byte[] bytes)
		{
			return false;
		}
	}
}
