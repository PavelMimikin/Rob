using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.PoliceBadgeRepository;

[BinarySerializable]
public class LocationPoliceBadgeRepositoryDescription
{
	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public LocationPoliceBadgeRepositoryDescription(Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
	{
	}
}
