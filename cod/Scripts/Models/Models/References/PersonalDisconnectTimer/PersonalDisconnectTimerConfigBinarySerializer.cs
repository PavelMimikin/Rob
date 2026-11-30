using Framework.Core.BinaryStream;

namespace Models.References.PersonalDisconnectTimer
{
	public static class PersonalDisconnectTimerConfigBinarySerializer
	{
		public static void WritePersonalDisconnectTimerConfig(this IBinaryWriteStream stream0, PersonalDisconnectTimerConfig value)
		{
		}

		public static bool TryReadPersonalDisconnectTimerConfig(this IBinaryReadStream stream0, out PersonalDisconnectTimerConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
