using Models.Data.SettingsOverride.Helicopters;

namespace Models.Models.HelicopterHandlingSettingsOverride;

public class HelicopterHandlingSettingsOverrideModel
{
	private readonly HelicopterHandlingSettingsOverrideData _data;

	public bool OverrideEnabled => false;

	public float MainRotorCruiseAcceleration => 0f;

	public float MainRotorThrustMaxAcceleration => 0f;

	public float MainRotorThrustMaxDeceleration => 0f;

	public float MaxPositiveVerticalVelocity => 0f;

	public float MaxNegativeVerticalVelocity => 0f;

	public float MaxHeightSoft => 0f;

	public float MaxHeightHard => 0f;

	public float LinearVelocityDamping => 0f;

	public float RotationResistanceAroundX => 0f;

	public float RotationResistanceAroundY => 0f;

	public float RotationResistanceAroundZ => 0f;

	public float TiltAccelerationAroundX => 0f;

	public float TiltAccelerationAroundZ => 0f;

	public float RotationAccelerationAroundY => 0f;

	public float MaxTiltAngleCos => 0f;

	public float TiltAdditionalForceModifier => 0f;

	public float SideSlipForceModifier => 0f;

	public float SideSlipTorqueModifier => 0f;

	public HelicopterHandlingSettingsOverrideModel(HelicopterHandlingSettingsOverrideData data)
	{
	}

	public void SetOverrideData(float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float maxHeightSoft, float maxHeightHard, float linearVelocityDamping, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float maxTiltAngleCos, float tiltAdditionalForceModifier, float sideSlipForceModifier, float sideSlipTorqueModifier)
	{
	}
}
