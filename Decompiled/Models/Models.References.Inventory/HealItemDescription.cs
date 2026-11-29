using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class HealItemDescription : MyEnumItem
{
	public int Health { get; }

	public HealItemDescription(string id, int index, int health)
		: base(null, 0)
	{
	}
}
