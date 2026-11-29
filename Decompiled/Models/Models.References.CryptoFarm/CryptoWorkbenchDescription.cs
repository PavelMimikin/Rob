using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CryptoFarm;

[BinarySerializable]
public class CryptoWorkbenchDescription : MyEnumItem
{
	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public InventoryItemDescription InventoryItem => null;

	public CollidersDescription Colliders { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 SpawnLootPoint { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public int VideoCardSlotsCount { get; }

	public int SpeedupSlotsCount { get; }

	public int CoolingSlotsCount { get; }

	public CryptoWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, int videoCardSlotsCount, int speedupSlotsCount, int coolingSlotsCount)
		: base(null, 0)
	{
	}
}
