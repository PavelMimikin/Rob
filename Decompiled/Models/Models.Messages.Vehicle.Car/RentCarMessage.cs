using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages.Vehicle.Car;

public class RentCarMessage : Message
{
	private readonly BattleEntityIdData _vehicleSpawnerEntityId;

	public int VehicleSpawnerEntityId => 0;

	public override string Type => null;

	public RentCarMessage(int vehicleSpawnerEntityId)
	{
	}

	public RentCarMessage()
	{
	}
}
