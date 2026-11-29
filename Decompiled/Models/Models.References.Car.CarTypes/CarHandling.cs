namespace Models.References.Car.CarTypes;

public class CarHandling
{
	public float ForwardMaxVelocity { get; }

	public float BackwardMaxVelocity { get; }

	public float ParkingVelocity { get; }

	public float ParkingVelocitySqr { get; }

	public float ParkingStopVelocity { get; }

	public float ParkingStopSqrVelocity { get; }

	public int ParkingMaxDuration { get; }

	public float FlipMaxLinearVelocity { get; }

	public float FlipMaxAngularVelocity { get; }

	public float AccelerationWindowMaxVelocity { get; }

	public float DriveAxleBias { get; }

	public float BrakeAxleBias { get; }

	public float HandBreakAcceleration { get; }

	public float DriftingLateralLinearVelocityRatioOnBackAxis { get; }

	public float FlipMaxLinearVelocitySqr { get; }

	public float FlipMaxAngularVelocitySqr { get; }

	public CarHandling(CarHandlingDescription carHandlingDescription)
	{
	}
}
