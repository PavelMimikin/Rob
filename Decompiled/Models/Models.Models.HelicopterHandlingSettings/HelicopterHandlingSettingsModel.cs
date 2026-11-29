using Models.Models.HelicopterHandlingSettingsOverride;
using Models.References.Helicopter;

namespace Models.Models.HelicopterHandlingSettings;

public class HelicopterHandlingSettingsModel
{
	private readonly HelicopterHandlingDescription _description;

	private readonly HelicopterHandlingSettingsOverrideModel _overrideModel;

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

	public HelicopterHandlingSettingsModel(HelicopterHandlingDescription description, HelicopterHandlingSettingsOverrideModel overrideModel)
	{
	}
}
