using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;

namespace Models.References.BreakableCollider
{
	public static class BreakableColliderSetDescriptionBinarySerializer
	{
		public static void WriteBreakableColliderSetDescription(this IBinaryWriteStream stream0, BreakableColliderSetDescription value)
		{
		}

		public static bool TryReadBreakableColliderSetDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, out BreakableColliderSetDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
