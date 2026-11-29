using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Storage;

[BinarySerializable]
public class StorageDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public InteractDescription InteractDescription { get; }

	public InventoryCellsSizeDescription InventoryCellsSizeDescription => null;

	public Vector3 InteractPoint { get; }

	public bool BreachWithoutKey { get; }

	public long BreachTime { get; }

	public Vector3 LootSpawnPoint { get; }

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public Func<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionFunc { get; }

	public StorageDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, InteractDescription interactDescription, Func<InventoryItemDescription> inventoryItemFunc, Func<InventoryCellsSizeDescription> inventoryCellsSizeDescriptionFunc, Vector3 interactPoint, bool breachWithoutKey, long breachTime, Vector3 lootSpawnPoint)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
