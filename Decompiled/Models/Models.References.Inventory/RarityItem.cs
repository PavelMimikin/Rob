using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public enum RarityItem
{
	NoRare,
	Common,
	Uncommon,
	Rare,
	Epic,
	Legendary,
	Exotic
}
