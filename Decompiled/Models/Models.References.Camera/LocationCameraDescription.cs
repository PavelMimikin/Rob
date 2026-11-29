using System;
using System.Numerics;
using Models.MathUtils;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Camera;

[BinarySerializable]
public class LocationCameraDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<PhysicsCameraDescription> PhysicsDescriptionFunc { get; }

	public PhysicsCameraDescription PhysicsDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public OBB[] ZoneObbs { get; }

	public Func<LocationSecurityAlarmDescription> SecurityAlarmFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarm => null;

	public LocationCameraDescription(string id, int index, int entityId, Func<PhysicsCameraDescription> physicsDescriptionFunc, Vector3 position, Quaternion orientation, OBB[] zoneObbs, Func<LocationSecurityAlarmDescription> securityAlarmFunc)
		: base(null, 0)
	{
	}

	public static LocationCameraDescription New(string id, int index, int entityId, PhysicsCameraDescription physicsDescription, Vector3 position, Quaternion orientation, OBB[] zoneObbs, LocationSecurityAlarmDescription securityAlarm)
	{
		return null;
	}
}
