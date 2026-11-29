using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatReduceIncomeDamageToOneMessage : Message
{
	private readonly IPrimitiveData<bool> _value;

	public bool Value => false;

	public override string Type => null;

	public CheatReduceIncomeDamageToOneMessage(bool value)
	{
	}

	public CheatReduceIncomeDamageToOneMessage()
	{
	}
}
