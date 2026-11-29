using Models.Models.VehicleSuspensionSettingsOverride;
using Models.References.Vehicle;

namespace Models.Models.VehicleSuspensionSettings;

public class VehicleSuspensionSettingsModel
{
	private readonly VehicleSuspensionDescription _suspensionDescription;

	private readonly VehicleSuspensionSettingsOverrideModel _overrideModel;

	public float SuspensionRestLength => 0f;

	public float SuspensionUpperLimit => 0f;

	public float SuspensionLowerLimit => 0f;

	public float SuspensionSpringStiffnessPercent => 0f;

	public float SuspensionSpringDamperCompressionPercent => 0f;

	public float SuspensionSpringDamperReboundPercent => 0f;

	public float WheelRadius => 0f;

	public float SuspensionSpringLengthOnMaxCompression => 0f;

	public float SuspensionSpringLengthOnMaxExtension => 0f;

	public float MinDistanceAlongSuspensionSpringBetweenLinkAndGround => 0f;

	public float MaxDistanceAlongSuspensionSpringBetweenLinkAndGround => 0f;

	public VehicleSuspensionSettingsModel(VehicleSuspensionDescription suspensionDescription, VehicleSuspensionSettingsOverrideModel overrideModel)
	{
	}
}
