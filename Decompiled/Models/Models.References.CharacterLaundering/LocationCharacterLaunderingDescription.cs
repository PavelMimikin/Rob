using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CharacterLaundering;

[BinarySerializable]
public class LocationCharacterLaunderingDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public LocationCharacterLaunderingDescription(string id, int index, int entityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		: base(null, 0)
	{
	}
}
