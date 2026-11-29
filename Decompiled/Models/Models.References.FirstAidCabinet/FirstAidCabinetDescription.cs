using System;
using System.Numerics;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.FirstAidCabinet;

[BinarySerializable]
public class FirstAidCabinetDescription : MyEnumItem
{
	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public CollidersDescription Colliders { get; }

	public Func<InventoryItemDescription> InventoryItemFunc { get; }

	public FirstAidCabinetDescription(string id, int index, CollidersDescription colliders, Func<InventoryItemDescription> inventoryItemFunc, Vector3 interactPoint, InteractDescription interactDescription)
		: base(null, 0)
	{
	}

	public InventoryItemDescription GetInventoryItem()
	{
		return null;
	}
}
