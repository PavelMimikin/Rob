using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class GetClanInfoMessage : Message
{
	private readonly IPrimitiveData<string> _clanId;

	public string ClanId => null;

	public override string Type => null;

	public GetClanInfoMessage(string clanId)
	{
	}

	public GetClanInfoMessage()
	{
	}
}
