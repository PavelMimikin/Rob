using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Models.Data.SettingsOverride.Vehicles;

namespace Models.Data.SettingsOverride.Helicopters
{
	public class HelicopterSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly HelicopterHandlingSettingsOverrideData _003CHandling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSuspensionSettingsOverrideData _003CSuspension_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterChassisSettingsOverrideData _003CChassis_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineSettingsOverrideData _003CEngine_003Ek__BackingField;

		public HelicopterHandlingSettingsOverrideData Handling
		{
			[CompilerGenerated]
			get
			{
				return _003CHandling_003Ek__BackingField;
			}
		}

		public VehicleSuspensionSettingsOverrideData Suspension
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension_003Ek__BackingField;
			}
		}

		public HelicopterChassisSettingsOverrideData Chassis
		{
			[CompilerGenerated]
			get
			{
				return _003CChassis_003Ek__BackingField;
			}
		}

		public VehicleEngineSettingsOverrideData Engine
		{
			[CompilerGenerated]
			get
			{
				return _003CEngine_003Ek__BackingField;
			}
		}
	}
}
