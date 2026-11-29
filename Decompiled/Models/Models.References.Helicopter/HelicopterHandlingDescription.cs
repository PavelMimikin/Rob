using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterHandlingDescription : MyEnumItem
{
	public float MainRotorCruiseAcceleration { get; }

	public float MainRotorThrustMaxAcceleration { get; }

	public float MainRotorThrustMaxDeceleration { get; }

	public float MaxPositiveVerticalVelocity { get; }

	public float MaxNegativeVerticalVelocity { get; }

	public float MaxHeightSoft { get; }

	public float MaxHeightHard { get; }

	public float LinearVelocityDamping { get; }

	public float RotationResistanceAroundX { get; }

	public float RotationResistanceAroundY { get; }

	public float RotationResistanceAroundZ { get; }

	public float TiltAccelerationAroundX { get; }

	public float TiltAccelerationAroundZ { get; }

	public float RotationAccelerationAroundY { get; }

	public float MaxTiltAngleDegree { get; }

	public float MaxTiltAngleCos { get; }

	public float TiltAdditionalForceModifier { get; }

	public float SideSlipForceModifier { get; }

	public float SideSlipTorqueModifier { get; }

	public HelicopterHandlingDescription(string id, int index, float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float linearVelocityDamping, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float maxTiltAngleDegree, float sideSlipForceModifier, float sideSlipTorqueModifier, float maxHeightSoft, float maxHeightHard, float tiltAdditionalForceModifier)
		: base(null, 0)
	{
	}
}
