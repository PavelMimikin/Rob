using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterChassisDescription : MyEnumItem
{
	public float FrictionAcceleration { get; }

	public HelicopterChassisDescription(string id, int index, float frictionAcceleration)
		: base(null, 0)
	{
	}
}
