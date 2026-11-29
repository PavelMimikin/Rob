using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class UserFindClanMessage : Message
{
	private readonly IPrimitiveData<string> _name;

	public string Name => null;

	public override string Type => null;

	public UserFindClanMessage(string name)
	{
	}

	public UserFindClanMessage()
	{
	}
}
