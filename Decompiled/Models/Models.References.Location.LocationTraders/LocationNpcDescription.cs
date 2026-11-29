using System;
using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.References.Trader;
using Models.References.VigilantNpc;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location.LocationTraders;

[BinarySerializable]
public class LocationNpcDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<NPCDescription> NpcDescriptionFunc { get; }

	public NPCDescription NpcDescription => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Func<TraderInventoryDescription> TraderInventoryFunc { get; }

	public TraderInventoryDescription? TraderInventory => null;

	public LocationVigilantNpcDescription? VigilantNpcDescription { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 InteractPoint { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies { get; }

	public LocationNpcDescription(string id, int index, int entityId, Func<NPCDescription> npcDescriptionFunc, Vector3 position, Quaternion orientation, Func<TraderInventoryDescription> traderInventoryFunc, LocationVigilantNpcDescription? vigilantNpcDescription, InteractDescription interactDescription, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		: base(null, 0)
	{
	}

	public static LocationNpcDescription New(string id, int index, int entityId, NPCDescription npcDescription, Vector3 position, Quaternion orientation, TraderInventoryDescription traderInventory, LocationVigilantNpcDescription? vigilantNpcDescription, InteractDescription interactDescription, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
		return null;
	}
}
