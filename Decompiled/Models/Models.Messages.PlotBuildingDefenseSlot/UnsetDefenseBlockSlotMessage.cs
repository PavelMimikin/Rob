using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.Messages.PlotBuildingDefenseSlot;

public abstract class UnsetDefenseBlockSlotMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<DefenseBlockModuleSlotDescription> _defenseBlockSlot;

	public int EntityId => 0;

	public DefenseBlockModuleSlotDescription DefenseBlockSlot => null;

	protected UnsetDefenseBlockSlotMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> @enum, int entityId, DefenseBlockModuleSlotDescription defenseModuleSlot)
	{
	}

	protected UnsetDefenseBlockSlotMessage(ReadOnlyEnum<DefenseBlockModuleSlotDescription> @enum)
	{
	}
}
