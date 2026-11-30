using System.Runtime.CompilerServices;
using Models.Data.SettingsOverride.Helicopters;
using Models.Models.HelicopterChassisSettingsOverride;
using Models.Models.HelicopterHandlingSettingsOverride;
using Models.Models.VehicleEngineSettingsOverride;
using Models.Models.VehicleSuspensionSettingsOverride;

namespace Models.Models.HelicopterSettingsOverride
{
	public class HelicopterSettingsOverrideModel
	{
		[CompilerGenerated]
		private readonly HelicopterHandlingSettingsOverrideModel _003CHandling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSuspensionSettingsOverrideModel _003CSuspension_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterChassisSettingsOverrideModel _003CChassis_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineSettingsOverrideModel _003CEngine_003Ek__BackingField;

		public HelicopterHandlingSettingsOverrideModel Handling
		{
			[CompilerGenerated]
			get
			{
				return _003CHandling_003Ek__BackingField;
			}
		}

		public VehicleSuspensionSettingsOverrideModel Suspension
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension_003Ek__BackingField;
			}
		}

		public HelicopterChassisSettingsOverrideModel Chassis
		{
			[CompilerGenerated]
			get
			{
				return _003CChassis_003Ek__BackingField;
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

		public HelicopterSettingsOverrideModel(HelicopterSettingsOverrideData data)
		{
		}
	}
}
