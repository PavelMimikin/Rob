using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterWheelsBaseDescription : MyEnumItem
{
	public float OffsetFromPivotY { get; }

	public float OffsetFromPivotZ { get; }

	public float Width { get; }

	public float Length { get; }

	public HelicopterWheelsBaseDescription(string id, int index, float offsetFromPivotY, float offsetFromPivotZ, float width, float length)
		: base(null, 0)
	{
	}
}
