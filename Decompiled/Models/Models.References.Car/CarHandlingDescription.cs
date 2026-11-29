using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarHandlingDescription : MyEnumItem
{
	public float DriveAxleBias { get; }

	public float BrakeAxleBias { get; }

	public float HandBreakAcceleration { get; }

	public float ForwardMaxVelocity { get; }

	public float BackwardMaxVelocity { get; }

	public float AccelerationWindowMaxVelocity { get; }

	public float ParkingVelocity { get; }

	public float ParkingStopVelocity { get; }

	public int ParkingMaxDuration { get; }

	public float FlipMaxLinearVelocity { get; }

	public float FlipMaxAngularVelocity { get; }

	public float DriftingLateralLinearVelocityRatioOnBackAxis { get; }

	public CarHandlingDescription(string id, int index, float driveAxleBias, float brakeAxleBias, float handBreakAcceleration, float forwardMaxVelocity, float backwardMaxVelocity, float accelerationWindowMaxVelocity, float parkingVelocity, float parkingStopVelocity, int parkingMaxDuration, float flipMaxLinearVelocity, float flipMaxAngularVelocity, float driftingLateralLinearVelocityRatioOnBackAxis)
		: base(null, 0)
	{
	}
}
