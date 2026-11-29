using Game.Battle.Entities.Vehicles.Models;

namespace Game.Battle.EntityModel.Helicopter.Models;

public class HelicopterClientModel : VehicleClientModel
{
	public HelicopterClientData ClientData { get; }

	public HelicopterThrustInputClientModel ThrustInput { get; }

	public HelicopterEngineClientModel Engine { get; }

	public HelicopterRotorClientModel MainRotor { get; }

	public HelicopterRotorClientModel SecondaryRotor { get; }

	public HelicopterAxleClientModel ForwardAxle { get; }

	public HelicopterAxleClientModel BackwardAxle { get; }
}
