using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CumulativeObjects;

[BinarySerializable]
public class LocationCumulativeChargerDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<CumulativeChargerDescription> DescriptionFunc { get; }

	public CumulativeChargerDescription CumulativeChargerDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public LocationCumulativeChargerDescription(string id, int index, int entityId, Func<CumulativeChargerDescription> descriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		: base(null, 0)
	{
	}

	public static LocationCumulativeChargerDescription New(string id, int index, int entityId, CumulativeChargerDescription description, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
		return null;
	}
}
