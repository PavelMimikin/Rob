using Models.References.Inventory;
using References.Attributes;

namespace Models.References.PoliceBadgeRepository;

[BinarySerializable]
public class PoliceBadgeRepositoryConfig
{
	public InventoryItemType AllowedItemType { get; }

	public PoliceBadgeRepositoryConfig(InventoryItemType allowedItemType)
	{
	}
}
