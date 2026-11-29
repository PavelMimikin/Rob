using Models.References.Colliders;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootObject.Generated;

[BinarySerializable]
public class LootObjectCollidersDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public LootObjectCollidersDescription(string id, int index, CollidersDescription colliders)
		: base(null, 0)
	{
	}
}
