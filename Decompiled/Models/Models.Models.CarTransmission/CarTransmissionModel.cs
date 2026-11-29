using Models.Data.Car;
using Models.Models.CarTransmissionSettings;

namespace Models.Models.CarTransmission;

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

	public bool IsGearShiftInProcess => false;

	public long GearShiftOverTs => 0L;

	public bool IsReverseGear => false;

	public bool IsNeutralGear => false;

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
