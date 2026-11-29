using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Roulette;

[BinarySerializable]
public class LocationRouletteDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public LocationRouletteDescription(string id, int index, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
		: base(null, 0)
	{
	}

	public static LocationRouletteDescription New(int index, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
	{
		return null;
	}
}
