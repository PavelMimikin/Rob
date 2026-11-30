using Framework.Core.BinaryStream;

namespace Models.References.Mail
{
	public static class MailConfigBinarySerializer
	{
		public static void WriteMailConfig(this IBinaryWriteStream stream0, MailConfig value)
		{
		}

		public static bool TryReadMailConfig(this IBinaryReadStream stream0, out MailConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
