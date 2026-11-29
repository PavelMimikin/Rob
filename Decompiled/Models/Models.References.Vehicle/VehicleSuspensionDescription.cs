using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle;

[BinarySerializable]
public class VehicleSuspensionDescription : MyEnumItem
{
	public float SuspensionRestLength { get; }

	public float SuspensionUpperLimit { get; }

	public float SuspensionLowerLimit { get; }

	public float SuspensionSpringStiffnessPercent { get; }

	public float SuspensionSpringDamperCompressionPercent { get; }

	public float SuspensionSpringDamperReboundPercent { get; }

	public float WheelRadius { get; }

	public VehicleSuspensionDescription(string id, int index, float suspensionRestLength, float wheelRadius, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float suspensionUpperLimit, float suspensionLowerLimit)
		: base(null, 0)
	{
	}
}
