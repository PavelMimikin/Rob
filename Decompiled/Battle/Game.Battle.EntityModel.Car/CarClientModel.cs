using System.Numerics;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.Car;
using Models.References.Car;

namespace Game.Battle.EntityModel.Car;

public class CarClientModel : VehicleClientModel
{
	private readonly CarModel _serverModel;

	public int Id => 0;

	public CarClientData ClientData { get; }

	public bool IsPlayerInsideCar { get; set; }

	public CarAxleClientModel ForwardAxle { get; }

	public CarAxleClientModel BackwardAxle { get; }

	public CarEngineModel CarEngineModel { get; }

	public CarDescription Description => null;

	public bool IsSirenModelEnabled => false;

	public float Speed { get; set; }

	public Vector3 PreviousPosition { get; set; }

	public long PreviousPositionTs { get; set; }

	public Vector3 Velocity { get; set; }

	public CarWheelsModel WheelsModel { get; }

	public CarClientModel(CarModel serverModel)
	{
	}

	public bool IsCarOnGroundByServerData()
	{
		return false;
	}

	public bool IsCarOnGroundByClientData()
	{
		return false;
	}
}
