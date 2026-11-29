using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Camera;

[BinarySerializable]
public class PhysicsCameraDescription : MyEnumItem
{
	public float Width { get; }

	public float Height { get; }

	public float Length { get; }

	public PhysicsCameraDescription(string id, int index, float width, float height, float length)
		: base(null, 0)
	{
	}
}
