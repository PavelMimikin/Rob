using System;
using System.Numerics;
using Framework.Replication.Enum;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BreakableCollider;

[BinarySerializable]
public class BreakableColliderSetDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public ReadOnlyEnum<LocationBreakableColliderDescription> BreakableColliders { get; }

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarmDescription => null;

	public BreakableColliderSetDescription(string id, int index, int entityId, Vector3 position, ReadOnlyEnum<LocationBreakableColliderDescription> breakableColliders, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc)
		: base(null, 0)
	{
	}

	public static BreakableColliderSetDescription New(string id, int index, int entityId, Vector3 position, ReadOnlyEnum<LocationBreakableColliderDescription> breakableColliders, LocationSecurityAlarmDescription securityAlarmDescription)
	{
		return null;
	}
}
