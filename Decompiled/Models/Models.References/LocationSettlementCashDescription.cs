using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class LocationSettlementCashDescription
{
	public int EntityId { get; }

	public int TaxEntityId { get; }

	public int ConquestEntityId { get; }

	public Vector3 CashPoint { get; }

	public Vector3 TaxPoint { get; }

	public Vector3 ConquestPoint { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public HashSet<PhysicsBodyId> TaxInteractIgnoreStaticBodies { get; }

	public HashSet<PhysicsBodyId> ConquestInteractIgnoreStaticBodies { get; }

	public InteractDescription TaxInteractDescription { get; }

	public InteractDescription ConquestInteractDescription { get; }

	public InteractDescription CashInteractDescription { get; }

	public LocationSettlementCashDescription(int entityId, int taxEntityId, int conquestEntityId, Vector3 cashPoint, Vector3 taxPoint, Vector3 conquestPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> taxInteractIgnoreStaticBodies, HashSet<PhysicsBodyId> conquestInteractIgnoreStaticBodies, InteractDescription taxInteractDescription, InteractDescription conquestInteractDescription, InteractDescription cashInteractDescription)
	{
	}
}
