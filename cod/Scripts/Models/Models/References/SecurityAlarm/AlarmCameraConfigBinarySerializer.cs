using Framework.Core.BinaryStream;

namespace Models.References.SecurityAlarm
{
	public static class AlarmCameraConfigBinarySerializer
	{
		public static void WriteAlarmCameraConfig(this IBinaryWriteStream stream0, AlarmCameraConfig value)
		{
		}

		public static bool TryReadAlarmCameraConfig(this IBinaryReadStream stream0, out AlarmCameraConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
