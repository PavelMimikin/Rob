using References.Attributes;

namespace Models.References.Vehicle.Settings;

[BinarySerializable]
public class VehicleConfig
{
	public int MaxWheelsCount { get; }

	public long LeaveDuration { get; }

	public long DelayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem { get; }

	public float SuspensionPredictionLength { get; }

	public float UnderWaterStateHysteresis { get; }

	public float UnderWaterLinearDrag { get; }

	public float UnderWaterAngularDrag { get; }

	public VehicleConfig(int maxWheelsCount, long leaveDuration, long delayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem, float suspensionPredictionLength, float underWaterStateHysteresis, float underWaterLinearDrag, float underWaterAngularDrag)
	{
	}
}
