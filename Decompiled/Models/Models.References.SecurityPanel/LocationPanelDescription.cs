using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.References.SecurityAlarm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.SecurityPanel;

[BinarySerializable]
public class LocationPanelDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<SecurityPanelDescription> PanelDescriptionFunc { get; }

	public SecurityPanelDescription PanelDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc { get; }

	public LocationSecurityAlarmDescription SecurityAlarmDescription => null;

	public LocationPanelDescription(string id, int index, int entityId, Func<SecurityPanelDescription> panelDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc)
		: base(null, 0)
	{
	}

	public static LocationPanelDescription New(string id, int index, int entityId, SecurityPanelDescription panelDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, LocationSecurityAlarmDescription securityAlarmDescription)
	{
		return null;
	}
}
