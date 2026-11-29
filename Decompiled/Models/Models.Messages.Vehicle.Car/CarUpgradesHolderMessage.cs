using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Models.CarUpgradesHolderModel;

namespace Models.Messages.Vehicle.Car;

public abstract class CarUpgradesHolderMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<CarUpgradesHolderTypeDescription> _holderType;

	public int EntityId => 0;

	public CarUpgradesHolderTypeDescription HolderType => null;

	protected CarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType)
	{
	}

	protected CarUpgradesHolderMessage()
	{
	}
}
