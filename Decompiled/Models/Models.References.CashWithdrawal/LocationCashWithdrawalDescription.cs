using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.CashWithdrawal;

[BinarySerializable]
public class LocationCashWithdrawalDescription
{
	public int EntityId { get; }

	public int NpcEntityId { get; }

	public int ContainerEntityId { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public LocationCashWithdrawalDescription(int entityId, int npcEntityId, int containerEntityId, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
	{
	}
}
