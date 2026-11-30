using Framework.Core.BinaryStream;

namespace Models.References.SecurityAlarm
{
	public static class LocationSecurityAlarmDescriptionBinarySerializer
	{
		public static void WriteLocationSecurityAlarmDescription(this IBinaryWriteStream stream0, LocationSecurityAlarmDescription value)
		{
		}

		public static bool TryReadLocationSecurityAlarmDescription(this IBinaryReadStream stream0, out LocationSecurityAlarmDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
