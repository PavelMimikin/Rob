using System.Runtime.CompilerServices;
using Models.Data.SettingsOverride.Cars;
using Models.Models.CarBurnoutSettingsOverride;
using Models.Models.CarPhysicsDragSettingsOverride;
using Models.Models.CarSteeringSettingsOverride;
using Models.Models.CarTireFrictionSettingsOverride;
using Models.Models.CarTransmissionSettingsOverride;
using Models.Models.CarUpgradesSettingsOverride;
using Models.Models.VehicleEngineSettingsOverride;
using Models.Models.VehicleSuspensionSettingsOverride;

namespace Models.Models.CarSettingsOverride
{
	public class CarSettingsOverrideModel
	{
		[CompilerGenerated]
		private readonly VehicleSuspensionSettingsOverrideModel _003CSuspension_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTireFrictionSettingsOverrideModel _003CTireFriction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarSteeringSettingsOverrideModel _003CSteering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTransmissionSettingsOverrideModel _003CTransmission_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarPhysicsDragSettingsOverrideModel _003CPhysicsDrag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarBurnoutSettingsOverrideModel _003CBurnout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineSettingsOverrideModel _003CEngine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesSettingsOverrideModel _003CUpgrades_003Ek__BackingField;

		public VehicleSuspensionSettingsOverrideModel Suspension
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension_003Ek__BackingField;
			}
		}

		public CarTireFrictionSettingsOverrideModel TireFriction
		{
			[CompilerGenerated]
			get
			{
				return _003CTireFriction_003Ek__BackingField;
			}
		}

		public CarSteeringSettingsOverrideModel Steering
		{
			[CompilerGenerated]
			get
			{
				return _003CSteering_003Ek__BackingField;
			}
		}

		public CarTransmissionSettingsOverrideModel Transmission
		{
			[CompilerGenerated]
			get
			{
				return _003CTransmission_003Ek__BackingField;
			}
		}

		public CarPhysicsDragSettingsOverrideModel PhysicsDrag
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsDrag_003Ek__BackingField;
			}
		}

		public CarBurnoutSettingsOverrideModel Burnout
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnout_003Ek__BackingField;
			}
		}

		public VehicleEngineSettingsOverrideModel Engine
		{
			[CompilerGenerated]
			get
			{
				return _003CEngine_003Ek__BackingField;
			}
		}

		public CarUpgradesSettingsOverrideModel Upgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgrades_003Ek__BackingField;
			}
		}

		public CarSettingsOverrideModel(CarSettingsOverrideData data)
		{
		}
	}
}
