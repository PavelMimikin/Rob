using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Buyer;

[BinarySerializable]
public class LocationBuyerDescription : MyEnumItem
{
	public int EntityId { get; }

	public int CashLootNodeEntityId { get; }

	public int InventoryEntityId { get; }

	public Vector3 Position { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public LocationBuyerDescription(string id, int index, int entityId, int inventoryEntityId, int cashLootNodeEntityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
		: base(null, 0)
	{
	}
}
