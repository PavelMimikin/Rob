using Models.Data.SettingsOverride.Vehicles;

namespace Models.Models.VehicleEngineSettingsOverride
{
	public class VehicleEngineSettingsOverrideModel
	{
		private readonly VehicleEngineSettingsOverrideData _data;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

		public long StartDuration
		{
			get
			{
				return 0L;
			}
		}

		public long StopDuration
		{
			get
			{
				return 0L;
			}
		}

		public float MinNormalizedSpeedForHandling
		{
			get
			{
				return 0f;
			}
		}

		public VehicleEngineSettingsOverrideModel(VehicleEngineSettingsOverrideData data)
		{
		}

		public void SetOverrideData(long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
		{
		}
	}
}
