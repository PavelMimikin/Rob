using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatAddRobberAuthorityMessage : Message
{
	private readonly IPrimitiveData<int> _amount;

	public int Amount => 0;

	public override string Type => null;

	public CheatAddRobberAuthorityMessage(int amount)
	{
	}

	public CheatAddRobberAuthorityMessage()
	{
	}
}
