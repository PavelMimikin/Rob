using System.Runtime.CompilerServices;
using Models.References.Vehicle.Settings;

namespace Models.ReferencesProject.Descriptions.Vehicle.Settings
{
	public static class VehicleConfigs
	{
		[CompilerGenerated]
		private static readonly VehicleConfig _003CDefault_003Ek__BackingField;

		public static VehicleConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static VehicleConfig New(int maxWheelsCount, long leaveDuration, long delayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem, float suspensionPredictionLength, float underWaterStateHysteresis, float underWaterLinearDrag, float underWaterAngularDrag)
		{
			return null;
		}
	}
}
