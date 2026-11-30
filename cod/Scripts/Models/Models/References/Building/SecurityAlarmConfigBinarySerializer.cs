using Framework.Core.BinaryStream;

namespace Models.References.Building
{
	public static class SecurityAlarmConfigBinarySerializer
	{
		public static void WriteSecurityAlarmConfig(this IBinaryWriteStream stream0, SecurityAlarmConfig value)
		{
		}

		public static bool TryReadSecurityAlarmConfig(this IBinaryReadStream stream0, out SecurityAlarmConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
