using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages;

public class RenameMessage : Message
{
	private readonly NicknameData _nickname;

	public string Nickname => null;

	public override string Type => null;

	public RenameMessage(string nickname)
	{
	}

	public RenameMessage()
	{
	}
}
