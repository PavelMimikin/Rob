using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatSprintSpeedMessage : Message
{
	private readonly IPrimitiveData<bool> _value;

	public bool Value => false;

	public override string Type => null;

	public CheatSprintSpeedMessage(bool value)
	{
	}

	public CheatSprintSpeedMessage()
	{
	}
}
