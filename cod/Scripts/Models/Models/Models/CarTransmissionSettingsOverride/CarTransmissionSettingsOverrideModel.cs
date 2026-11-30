using System.Collections.Generic;
using Models.Data.SettingsOverride.Cars;
using Models.References.Car.Transmission;

namespace Models.Models.CarTransmissionSettingsOverride
{
	public class CarTransmissionSettingsOverrideModel
	{
		private readonly CarTransmissionSettingsOverrideData _data;

		private int _dataVersion;

		private List<CarTransmissionGearDescription> _forwardGears;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

		public IReadOnlyList<CarTransmissionGearDescription> ForwardGears
		{
			get
			{
				return null;
			}
		}

		public float DriveForceAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float ReverseDriveForceAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public float BrakeForceAcceleration
		{
			get
			{
				return 0f;
			}
		}

		public long GearShiftDuration
		{
			get
			{
				return 0L;
			}
		}

		public long GearShiftCooldown
		{
			get
			{
				return 0L;
			}
		}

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
}
