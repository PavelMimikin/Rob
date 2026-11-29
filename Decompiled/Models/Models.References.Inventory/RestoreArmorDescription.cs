using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class RestoreArmorDescription : MyEnumItem
{
	public int SegmentsCount { get; }

	public RestoreArmorDescription(string id, int index, int segmentsCount)
		: base(null, 0)
	{
	}
}
