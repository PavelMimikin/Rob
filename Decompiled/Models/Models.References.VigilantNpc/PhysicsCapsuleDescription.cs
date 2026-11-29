using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.VigilantNpc;

[BinarySerializable]
public class PhysicsCapsuleDescription : MyEnumItem
{
	public float Length { get; }

	public float Radius { get; }

	public PhysicsCapsuleDescription(string id, int index, float length, float radius)
		: base(null, 0)
	{
	}
}
