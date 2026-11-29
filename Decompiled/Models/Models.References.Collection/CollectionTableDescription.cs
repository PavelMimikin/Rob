using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Collection;

[BinarySerializable]
public class CollectionTableDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc;

	public InventoryItemDescription InventoryItem => null;

	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 RewardPosition { get; }

	public Vector3 RewardInteractPoint { get; }

	public Vector3 LootSpawnPoint { get; }

	public CollectionTableDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Vector3 interactPoint, InteractDescription interactDescription, Vector3 rewardPosition, Vector3 rewardInteractPoint, Vector3 lootSpawnPoint)
		: base(null, 0)
	{
	}
}
