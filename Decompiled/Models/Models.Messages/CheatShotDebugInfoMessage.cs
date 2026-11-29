using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatShotDebugInfoMessage : Message
{
	private readonly IPrimitiveData<bool> _enable;

	public bool Enable => false;

	public override string Type => null;

	public CheatShotDebugInfoMessage(bool enable)
	{
	}

	public CheatShotDebugInfoMessage()
	{
	}
}
