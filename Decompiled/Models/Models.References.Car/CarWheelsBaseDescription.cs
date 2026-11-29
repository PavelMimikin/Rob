using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarWheelsBaseDescription : MyEnumItem
{
	public float WheelBaseLength { get; }

	public float WheelBaseWidth { get; }

	public float WheelBaseOffsetZ { get; }

	public CarWheelsBaseDescription(string id, int index, float wheelBaseLength, float wheelBaseWidth, float wheelBaseOffsetZ)
		: base(null, 0)
	{
	}
}
