using Models.References.Inventory;
using References.Attributes;

namespace Models.References.PersonalRepository;

[BinarySerializable]
public class PersonalRepositoryConfig
{
	public InventoryItemType AllowedItemType { get; }

	public int BaseLinesCount { get; }

	public PersonalRepositoryConfig(InventoryItemType allowedItemType, int baseLinesCount)
	{
	}
}
