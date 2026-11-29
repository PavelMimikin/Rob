using System;
using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.EnumItem;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.BreakableCollider;

[BinarySerializable]
public class LocationBreakableColliderDescription : EnumItem
{
	public int EntityId { get; }

	public Func<BreakableColliderDescription> BreakableColliderDescriptionFunc { get; }

	public BreakableColliderDescription BreakableColliderDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 Size { get; }

	public bool IsBreakableByRequest { get; }

	public int WindowIndex { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public LocationBreakableColliderDescription(string id, int index, int entityId, Func<BreakableColliderDescription> breakableColliderDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 size, bool isBreakableByRequest, int windowIndex, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		: base(null, 0)
	{
	}

	public static LocationBreakableColliderDescription New(string id, int index, int entityId, BreakableColliderDescription breakableColliderDescription, Vector3 position, Quaternion orientation, Vector3 size, bool isBreakableByRequest, int windowIndex, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
		return null;
	}
}
