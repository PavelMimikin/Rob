using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Party;

public class AcceptPartyMessage : Message
{
	private readonly IPrimitiveData<string> _partyId;

	public string PartyId => null;

	public override string Type => null;

	public AcceptPartyMessage(string partyId)
	{
	}

	public AcceptPartyMessage()
	{
	}
}
