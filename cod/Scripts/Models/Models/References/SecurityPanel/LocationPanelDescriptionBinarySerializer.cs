using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;

namespace Models.References.SecurityPanel
{
	public static class LocationPanelDescriptionBinarySerializer
	{
		public static void WriteLocationPanelDescription(this IBinaryWriteStream stream0, LocationPanelDescription value)
		{
		}

		public static bool TryReadLocationPanelDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<SecurityPanelDescription> SecurityPanelDescriptionEnum, out LocationPanelDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
