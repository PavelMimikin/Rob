using System.Collections.Generic;
using Models.Data.SettingsOverride.Cars;
using Models.References.Car.Transmission;

namespace Models.Models.CarTransmissionSettingsOverride;

public class CarTransmissionSettingsOverrideModel
{
	private readonly CarTransmissionSettingsOverrideData _data;

	private int _dataVersion;

	private List<CarTransmissionGearDescription> _forwardGears;

	public bool OverrideEnabled => false;

	public IReadOnlyList<CarTransmissionGearDescription> ForwardGears => null;

	public float DriveForceAcceleration => 0f;

	public float ReverseDriveForceAcceleration => 0f;

	public float BrakeForceAcceleration => 0f;

	public long GearShiftDuration => 0L;

	public long GearShiftCooldown => 0L;

	public CarTransmissionSettingsOverrideModel(CarTransmissionSettingsOverrideData data)
	{
	}

	public void SetOverrideData(byte[] forwardGears, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown)
	{
	}

	private void AlignLocalVersionWithDataVersion()
	{
	}
}
