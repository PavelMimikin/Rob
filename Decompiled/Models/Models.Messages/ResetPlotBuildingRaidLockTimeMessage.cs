using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class ResetPlotBuildingRaidLockTimeMessage : Message
{
	private readonly IPrimitiveData<int> _entityId;

	public int EntityId => 0;

	public override string Type => null;

	public ResetPlotBuildingRaidLockTimeMessage(int entityId)
	{
	}

	public ResetPlotBuildingRaidLockTimeMessage()
	{
	}
}
