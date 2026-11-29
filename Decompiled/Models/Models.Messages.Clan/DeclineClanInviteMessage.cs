using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan;

public class DeclineClanInviteMessage : Message
{
	private readonly IPrimitiveData<string> _clanId;

	public string ClanId => null;

	public override string Type => null;

	public DeclineClanInviteMessage(string clanId)
	{
	}

	public DeclineClanInviteMessage()
	{
	}
}
