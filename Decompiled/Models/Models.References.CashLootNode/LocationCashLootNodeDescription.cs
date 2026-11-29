using System.Numerics;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CashLootNode;

[BinarySerializable]
public class LocationCashLootNodeDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public bool IsLongRange { get; }

	public LocationCashLootNodeDescription(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, bool isLongRange)
		: base(null, 0)
	{
	}
}
