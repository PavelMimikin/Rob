using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Messages.Vehicle;

public class CheatSetVehicleDrownedMessage : Message
{
	private readonly BattleEntityIdData _vehicleEntityId;

	private readonly IPrimitiveData<bool> _drownedState;

	public override string Type => null;

	public int VehicleEntityId => 0;

	public bool DrownedState => false;

	public CheatSetVehicleDrownedMessage(int vehicleEntityId, bool drownedState)
	{
	}

	public CheatSetVehicleDrownedMessage()
	{
	}
}
