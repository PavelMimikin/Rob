using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Party;

public class KickFromPartyMessage : Message
{
	private readonly IPrimitiveData<long> _publicId;

	public long PublicId => 0L;

	public override string Type => null;

	public KickFromPartyMessage(long publicId)
	{
	}

	public KickFromPartyMessage()
	{
	}
}
