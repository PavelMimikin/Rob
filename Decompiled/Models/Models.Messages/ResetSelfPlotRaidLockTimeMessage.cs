using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class ResetSelfPlotRaidLockTimeMessage : Message
{
	private readonly IPrimitiveData<long> _ownerPublicId;

	public long OwnerPublicId => 0L;

	public override string Type => null;

	public ResetSelfPlotRaidLockTimeMessage(long ownerEntityId)
	{
	}

	public ResetSelfPlotRaidLockTimeMessage()
	{
	}
}
