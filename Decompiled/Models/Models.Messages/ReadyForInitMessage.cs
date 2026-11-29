using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class ReadyForInitMessage : Message
{
	private readonly IPrimitiveData<bool> _isReconnectToActiveSession;

	public bool IsReconnectToActiveSession => false;

	public override string Type => null;

	public ReadyForInitMessage(bool isReconnectToActiveSession)
	{
	}

	public ReadyForInitMessage()
	{
	}
}
