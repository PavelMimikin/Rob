using Framework.Replication.Enum;
using Models.References.Helicopter;

namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterHandlingDescriptions
{
	private static readonly Enum<HelicopterHandlingDescription> _enum;

	public static ReadOnlyEnum<HelicopterHandlingDescription> Enum => null;

	public static HelicopterHandlingDescription RomanovR22_1 { get; }

	public static HelicopterHandlingDescription RomanovR8_1 { get; }

	private static HelicopterHandlingDescription New(string id, float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float linearVelocityDamping, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float maxTiltAngleDegree, float sideSlipForceModifier, float sideSlipTorqueModifier, float maxHeightSoft, float maxHeightHard, float tiltAdditionalForceModifier)
	{
		return null;
	}
}
