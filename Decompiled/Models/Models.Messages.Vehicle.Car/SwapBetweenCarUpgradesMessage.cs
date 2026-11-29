using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car.Upgrades;

namespace Models.Messages.Vehicle.Car;

public class SwapBetweenCarUpgradesMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<int> _upgradeType;

	private readonly IPrimitiveData<int> _firstSlotIndex;

	private readonly IPrimitiveData<int> _secondSlotIndex;

	public int EntityId => 0;

	public CarUpgradeType UpgradeType => CarUpgradeType.Alarm;

	public int FirstSlotIndex => 0;

	public int SecondSlotIndex => 0;

	public override string Type => null;

	public SwapBetweenCarUpgradesMessage(int entityId, CarUpgradeType upgradeType, int firstSlotIndex, int secondSlotIndex)
	{
	}

	public SwapBetweenCarUpgradesMessage()
	{
	}
}
