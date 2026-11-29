using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.CargoInventory;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Shelving;

[BinarySerializable]
public class ShelvingDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public CargoInventoryDescription CargoInventoryDescription { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public bool IsProtected { get; }

	public long BreachTime { get; }

	public Vector3 LootSpawnPoint { get; }

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public ShelvingDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, CargoInventoryDescription cargoInventoryDescription, Vector3 interactPoint, InteractDescription interactDescription, bool isProtected, long breachTime, Vector3 lootSpawnPoint)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
