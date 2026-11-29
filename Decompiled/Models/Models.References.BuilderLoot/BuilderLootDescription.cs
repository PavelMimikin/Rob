using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BuilderLoot;

[BinarySerializable]
public class BuilderLootDescription : MyEnumItem
{
	public int MaxInventoryPagesCount { get; }

	public int MaxCargoInventoryPagesCount { get; }

	public float Height { get; }

	public InteractDescription InteractDescription { get; }

	public BuilderLootDescription(string id, int index, int maxInventoryPagesCount, int maxCargoInventoryPagesCount, float height, InteractDescription interactDescription)
		: base(null, 0)
	{
	}
}
