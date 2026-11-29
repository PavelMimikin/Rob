using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan;

public class SendClanRequestMessage : Message
{
	private readonly IPrimitiveData<string> _clanId;

	public string ClanId => null;

	public override string Type => null;

	public SendClanRequestMessage(string clanId)
	{
	}

	public SendClanRequestMessage()
	{
	}
}
