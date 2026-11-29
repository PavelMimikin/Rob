using Models.Data.SettingsOverride.Vehicles;

namespace Models.Models.VehicleSuspensionSettingsOverride;

public class VehicleSuspensionSettingsOverrideModel
{
	private readonly VehicleSuspensionSettingsOverrideData _data;

	public bool OverrideEnabled => false;

	public float SuspensionRestLength => 0f;

	public float SuspensionUpperLimit => 0f;

	public float SuspensionLowerLimit => 0f;

	public float SuspensionSpringStiffnessPercent => 0f;

	public float SuspensionSpringDamperCompressionPercent => 0f;

	public float SuspensionSpringDamperReboundPercent => 0f;

	public float WheelRadius => 0f;

	public VehicleSuspensionSettingsOverrideModel(VehicleSuspensionSettingsOverrideData data)
	{
	}

	public void SetOverrideData(float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius)
	{
	}
}
