using Framework.Core.BinaryStream;

namespace Models.Utils.Data
{
	public static class StringDataExtension
	{
		public static void WriteNullableString(this IBinaryWriteStream stream, string value)
		{
		}

		public static void WriteNullableString(this IBinaryWriteStream stream, string value, int maxLength)
		{
		}

		public static bool TryReadNullableString(this IBinaryReadStream stream, out string value)
		{
			value = null;
			return false;
		}

		public static bool TryReadNullableString(this IBinaryReadStream stream, out string value, int maxLength)
		{
			value = null;
			return false;
		}
	}
}
