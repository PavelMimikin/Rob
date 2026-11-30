using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class SerializationConfigBinarySerializer
	{
		public static void WriteSerializationConfig(this IBinaryWriteStream stream0, SerializationConfig value)
		{
		}

		public static bool TryReadSerializationConfig(this IBinaryReadStream stream0, out SerializationConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
