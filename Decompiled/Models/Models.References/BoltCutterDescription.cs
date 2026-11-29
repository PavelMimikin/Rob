using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class BoltCutterDescription : MyEnumItem
{
	public bool IsConsumable { get; }

	public BoltCutterDescription(string id, int index, bool isConsumable)
		: base(null, 0)
	{
	}
}
