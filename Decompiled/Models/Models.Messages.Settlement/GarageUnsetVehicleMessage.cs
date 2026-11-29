using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data;

namespace Models.Messages.Settlement;

public abstract class GarageUnsetVehicleMessage<T> : Message where T : class, IEnumItem
{
	private readonly IPrimitiveData<T> _slot;

	private readonly BattleEntityIdData _entityId;

	public T Slot => null;

	public int EntityId => 0;

	protected GarageUnsetVehicleMessage(ReadOnlyEnum<T> @enum, int entityId, T slot)
	{
	}

	protected GarageUnsetVehicleMessage(ReadOnlyEnum<T> @enum)
	{
	}
}
