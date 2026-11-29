using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Chat;

public class AddUserInBlacklistMessage : Message
{
	private readonly IPrimitiveData<long> _publicId;

	public long PublicId => 0L;

	public override string Type => null;

	public AddUserInBlacklistMessage(long publicId)
	{
	}

	public AddUserInBlacklistMessage()
	{
	}
}
