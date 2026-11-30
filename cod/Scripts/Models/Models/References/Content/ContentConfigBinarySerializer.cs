using Framework.Core.BinaryStream;

namespace Models.References.Content
{
	public static class ContentConfigBinarySerializer
	{
		public static void WriteContentConfig(this IBinaryWriteStream stream0, ContentConfig value)
		{
		}

		public static bool TryReadContentConfig(this IBinaryReadStream stream0, out ContentConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
