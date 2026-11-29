using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.EOS;

public class ClientIntegrityViolatedMessage : Message
{
	private readonly IPrimitiveData<int> _violationType;

	public int ViolationType => 0;

	public override string Type => null;

	public ClientIntegrityViolatedMessage(int violationType)
	{
	}

	public ClientIntegrityViolatedMessage()
	{
	}
}
