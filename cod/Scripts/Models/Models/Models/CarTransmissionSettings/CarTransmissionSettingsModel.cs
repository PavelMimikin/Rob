using System.Collections.Generic;
using Models.Models.CarTransmissionSettingsOverride;
using Models.Models.CarUpgradesSettings;
using Models.Models.CarUpgradesSlots;
using Models.References.Car.CarTypes;
using Models.References.Car.Transmission;

namespace Models.Models.CarTransmissionSettings
{
	public class CarTransmissionSettingsModel
	{
		private readonly CarTransmissionDescription _transmissionDescription;

		private readonly CarTransmissionSettingsOverrideModel _overrideModel;

		public IReadOnlyList<CarTransmissionGearDescription> ForwardGears
		{
			get
			{
				return null;
			}
		}

		public int LastGear
		{
			get
			{
				return 0;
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

		public CarTransmissionSettingsModel(CarTransmissionDescription transmissionDescription, CarTransmissionSettingsOverrideModel overrideModel)
		{
		}

		public float GetShiftUpVelocityInGear(int gear, CarHandling handling, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots)
		{
			return 0f;
		}

		public float GetShiftDownVelocityInGear(int gear, CarHandling handling)
		{
			return 0f;
		}

		public bool TryGetForwardGearDescription(int gear, out CarTransmissionGearDescription gearDescription)
		{
			gearDescription = null;
			return false;
		}
	}
}
