using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.HideObject;

[BinarySerializable]
public class LocationHideObjectDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<HideObjectDescription> HideObjectDescriptionFunc { get; }

	public HideObjectDescription HideObjectDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public InteractDescription InteractDescription { get; }

	public LocationHideObjectDescription(string id, int index, int entityId, Func<HideObjectDescription> hideObjectDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription)
		: base(null, 0)
	{
	}

	public static LocationHideObjectDescription New(string id, int index, int entityId, HideObjectDescription hideObjectDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription)
	{
		return null;
	}
}
