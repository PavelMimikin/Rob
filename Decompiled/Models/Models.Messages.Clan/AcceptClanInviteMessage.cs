using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan;

public class AcceptClanInviteMessage : Message
{
	private readonly IPrimitiveData<string> _clanId;

	public string ClanId => null;

	public override string Type => null;

	public AcceptClanInviteMessage(string clanId)
	{
	}

	public AcceptClanInviteMessage()
	{
	}
}
