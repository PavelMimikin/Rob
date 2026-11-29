using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Party;

public class DeclinePartyMessage : Message
{
	private readonly IPrimitiveData<string> _partyId;

	public string PartyId => null;

	public override string Type => null;

	public DeclinePartyMessage(string partyId)
	{
	}

	public DeclinePartyMessage()
	{
	}
}
