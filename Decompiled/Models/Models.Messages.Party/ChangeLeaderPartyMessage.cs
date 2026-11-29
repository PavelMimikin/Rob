using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Party;

public class ChangeLeaderPartyMessage : Message
{
	private readonly IPrimitiveData<long> _publicId;

	public long PublicId => 0L;

	public override string Type => null;

	public ChangeLeaderPartyMessage(long publicId)
	{
	}

	public ChangeLeaderPartyMessage()
	{
	}
}
