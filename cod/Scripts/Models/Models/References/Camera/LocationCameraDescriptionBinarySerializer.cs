using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;

namespace Models.References.Camera
{
	public static class LocationCameraDescriptionBinarySerializer
	{
		public static void WriteLocationCameraDescription(this IBinaryWriteStream stream0, LocationCameraDescription value)
		{
		}

		public static bool TryReadLocationCameraDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<PhysicsCameraDescription> PhysicsCameraDescriptionEnum, out LocationCameraDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
