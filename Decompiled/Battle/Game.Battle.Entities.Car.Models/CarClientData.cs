using Game.Battle.Entities.Vehicles.Models;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;

namespace Game.Battle.Entities.Car.Models;

public class CarClientData
{
	private readonly CarWheelClientData[] _wheels;

	public float SteeringAngle;

	public bool IsBurnout;

	public bool IsWarped;

	public VehiclePhysicsDataModel PhysicsData { get; }

	public CarDriveInputModel DriveInput { get; }

	public CarHandBrakeInputModel HandBrakeInput { get; }

	public CarBurnoutInputModel BurnoutInput { get; }

	public CarWheelClientData FlWheel { get; }

	public CarWheelClientData FrWheel { get; }

	public CarWheelClientData BlWheel { get; }

	public CarWheelClientData BrWheel { get; }

	public CarWheelClientData GetWheel(int index)
	{
		return null;
	}
}
