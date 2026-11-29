using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class ThrowableItemTypeDescription : MyEnumItem
{
	public bool HasCooldown => false;

	public long Cooldown { get; }

	public ThrowableItemTypeDescription(string id, int index, long cooldown)
		: base(null, 0)
	{
	}
}
