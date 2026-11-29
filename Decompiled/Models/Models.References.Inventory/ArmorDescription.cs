using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class ArmorDescription : MyEnumItem
{
	public int SegmentsCount { get; }

	public float BlockingRate { get; }

	public ArmorDescription(string id, int index, int segmentsCount, float blockingRate)
		: base(null, 0)
	{
	}
}
