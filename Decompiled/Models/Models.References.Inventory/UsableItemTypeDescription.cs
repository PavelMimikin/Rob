using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class UsableItemTypeDescription : MyEnumItem
{
	public bool HasCooldown => false;

	public long Cooldown { get; }

	public UsableItemTypeDescription(string id, int index, long cooldown)
		: base(null, 0)
	{
	}
}
