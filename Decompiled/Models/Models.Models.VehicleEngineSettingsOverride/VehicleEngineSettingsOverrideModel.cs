using Models.Data.SettingsOverride.Vehicles;

namespace Models.Models.VehicleEngineSettingsOverride;

public class VehicleEngineSettingsOverrideModel
{
	private readonly VehicleEngineSettingsOverrideData _data;

	public bool OverrideEnabled => false;

	public long StartDuration => 0L;

	public long StopDuration => 0L;

	public float MinNormalizedSpeedForHandling => 0f;

	public VehicleEngineSettingsOverrideModel(VehicleEngineSettingsOverrideData data)
	{
	}

	public void SetOverrideData(long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
	{
	}
}
