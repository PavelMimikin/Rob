using Framework.Core.BinaryStream;

namespace Models.References.Mail
{
	public static class MailDescriptionBinarySerializer
	{
		public static void WriteMailDescription(this IBinaryWriteStream stream0, MailDescription value)
		{
		}

		public static bool TryReadMailDescription(this IBinaryReadStream stream0, out MailDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
