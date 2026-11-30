using Models.Data.Car;
using Models.Models.CarTransmissionSettings;

namespace Models.Models.CarTransmission
{
	public class CarTransmissionModel
	{
		private readonly CarTransmissionData _data;

		private readonly CarTransmissionSettingsModel _settings;

		public int Gear
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsGearShiftInProcess
		{
			get
			{
				return false;
			}
		}

		public long GearShiftOverTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsReverseGear
		{
			get
			{
				return false;
			}
		}

		public bool IsNeutralGear
		{
			get
			{
				return false;
			}
		}

		public CarTransmissionModel(CarTransmissionData data, CarTransmissionSettingsModel settings)
		{
		}

		public bool IsGearShiftOnCooldown(long now)
		{
			return false;
		}

		public void StartGearShiftProcess(long now)
		{
		}

		public void StopGearShiftProcess()
		{
		}
	}
}
