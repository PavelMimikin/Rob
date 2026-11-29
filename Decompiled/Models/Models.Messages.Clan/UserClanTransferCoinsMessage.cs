using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan;

public class UserClanTransferCoinsMessage : Message
{
	private readonly IPrimitiveData<int> _amount;

	public int Amount => 0;

	public override string Type => null;

	public UserClanTransferCoinsMessage(int amount)
	{
	}

	public UserClanTransferCoinsMessage()
	{
	}
}
