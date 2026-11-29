using Models.References.Vehicle.Settings;

namespace Models.ReferencesProject.Descriptions.Vehicle.Settings;

public static class VehicleConfigs
{
	public static VehicleConfig Default { get; }

	private static VehicleConfig New(int maxWheelsCount, long leaveDuration, long delayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem, float suspensionPredictionLength, float underWaterStateHysteresis, float underWaterLinearDrag, float underWaterAngularDrag)
	{
		return null;
	}
}
