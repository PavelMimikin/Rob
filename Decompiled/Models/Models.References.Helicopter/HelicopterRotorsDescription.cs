using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterRotorsDescription : MyEnumItem
{
	public Vector3 MainRotorLocalPositionRelativeToPivot { get; }

	public HelicopterRotorsDescription(string id, int index, in Vector3 mainRotorLocalPositionRelativeToPivot)
		: base(null, 0)
	{
	}
}
