using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Party;

public class InvitePartyMessage : Message
{
	private readonly IPrimitiveData<long> _publicId;

	public long PublicId => 0L;

	public override string Type => null;

	public InvitePartyMessage(long publicId)
	{
	}

	public InvitePartyMessage()
	{
	}
}
