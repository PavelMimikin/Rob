using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootNode;

[BinarySerializable]
public class LootNodeDescription : MyEnumItem
{
	public bool IsLocked { get; }

	public int CompletelyLootedCumulativePoints { get; }

	public LootNodeDescription(string id, int index, bool isLocked, int completelyLootedCumulativePoints)
		: base(null, 0)
	{
	}
}
