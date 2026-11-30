using Models.Models.VehicleEngineSettingsOverride;
using Models.References.Vehicle;

namespace Models.Models.VehicleEngineSettings
{
	public class VehicleEngineSettingsModel
	{
		private readonly VehicleEngineDescription _description;

		private readonly VehicleEngineSettingsOverrideModel _overrideModel;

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

		public VehicleEngineSettingsModel(VehicleEngineDescription description, VehicleEngineSettingsOverrideModel overrideModel)
		{
		}
	}
}
