using Models.Data.SettingsOverride.Helicopters;

namespace Models.Models.HelicopterChassisSettingsOverride;

public class HelicopterChassisSettingsOverrideModel
{
	private readonly HelicopterChassisSettingsOverrideData _data;

	public bool OverrideEnabled => false;

	public float FrictionAcceleration => 0f;

	public HelicopterChassisSettingsOverrideModel(HelicopterChassisSettingsOverrideData data)
	{
	}

	public void SetOverrideData(float frictionAcceleration)
	{
	}
}
