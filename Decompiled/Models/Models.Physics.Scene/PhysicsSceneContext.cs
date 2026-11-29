using Models.Physics.BVHTree;
using Models.Physics.BroadPhase.BroadPhaseContacts;
using Models.Physics.PhysicsInertiaTensorCalculator;
using Models.Physics.PhysicsOverlaps;
using Models.Physics.PhysicsRaycaster;
using Models.Physics.RegularGrid;
using Models.References.Physics;

namespace Models.Physics.Scene;

public class PhysicsSceneContext
{
	public PhysicsSceneSettingsDescription Settings { get; }

	public IBVHTree BvhTree { get; }

	public IPhysicsRegularGrid RegularGrid { get; }

	public IBroadPhaseContacts BroadPhaseContacts { get; }

	public IPhysicsRaycaster Raycaster { get; }

	public IPhysicsOverlaps Overlaps { get; }

	public IPhysicsInertiaTensorCalculator InertiaTensorCalculator { get; }

	public float PhysicsTickDeltaTime { get; }

	public PhysicsSceneContext(PhysicsSceneSettingsDescription settings, IBVHTree bvhTree, IBroadPhaseContacts broadPhaseContacts, float physicsTickDeltaTime, IPhysicsRaycaster raycaster, IPhysicsInertiaTensorCalculator inertiaTensorCalculator, IPhysicsRegularGrid regularGrid, IPhysicsOverlaps overlaps)
	{
	}
}
