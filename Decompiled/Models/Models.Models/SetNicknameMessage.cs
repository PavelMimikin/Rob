using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Models;

public class SetNicknameMessage : Message
{
	private readonly IPrimitiveData<string> _nickname;

	public string Nickname => null;

	public override string Type => null;

	public SetNicknameMessage(string nickname)
	{
	}

	public SetNicknameMessage()
	{
	}
}
