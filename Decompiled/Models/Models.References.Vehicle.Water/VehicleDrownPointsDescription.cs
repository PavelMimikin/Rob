using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Water;

[BinarySerializable]
public class VehicleDrownPointsDescription : MyEnumItem
{
	public Vector3 DrownPointRelativeToPivot { get; }

	public VehicleDrownPointsDescription(string id, int index, in Vector3 drownPointRelativeToPivot)
		: base(null, 0)
	{
	}
}
