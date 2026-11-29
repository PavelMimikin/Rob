using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan;

public class KickClanMessage : Message
{
	private readonly IPrimitiveData<long> _publicId;

	public long PublicId => 0L;

	public override string Type => null;

	public KickClanMessage(long publicId)
	{
	}

	public KickClanMessage()
	{
	}
}
