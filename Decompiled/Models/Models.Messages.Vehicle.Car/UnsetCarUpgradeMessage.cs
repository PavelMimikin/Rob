using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car.Upgrades;

namespace Models.Messages.Vehicle.Car;

public class UnsetCarUpgradeMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<int> _upgradeType;

	private readonly IPrimitiveData<int> _slotIndex;

	public int EntityId => 0;

	public CarUpgradeType UpgradeType => CarUpgradeType.Alarm;

	public int SlotIndex => 0;

	public override string Type => null;

	public UnsetCarUpgradeMessage(int entityId, CarUpgradeType upgradeType, int slotIndex)
	{
	}

	public UnsetCarUpgradeMessage()
	{
	}
}
