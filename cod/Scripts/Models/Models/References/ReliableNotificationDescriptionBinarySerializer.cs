using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class ReliableNotificationDescriptionBinarySerializer
	{
		public static void WriteReliableNotificationDescription(this IBinaryWriteStream stream0, ReliableNotificationDescription value)
		{
		}

		public static bool TryReadReliableNotificationDescription(this IBinaryReadStream stream0, out ReliableNotificationDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
