using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan;

public class ApproveClanRequestMessage : Message
{
	private readonly IPrimitiveData<long> _publicId;

	public long PublicId => 0L;

	public override string Type => null;

	public ApproveClanRequestMessage(long publicId)
	{
	}

	public ApproveClanRequestMessage()
	{
	}
}
