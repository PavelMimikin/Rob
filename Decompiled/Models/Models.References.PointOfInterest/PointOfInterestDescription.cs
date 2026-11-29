using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.PointOfInterest;

[BinarySerializable]
public class PointOfInterestDescription : MyEnumItem
{
	public long UseTime { get; }

	public PointOfInterestDescription(string id, int index, long useTime)
		: base(null, 0)
	{
	}
}
