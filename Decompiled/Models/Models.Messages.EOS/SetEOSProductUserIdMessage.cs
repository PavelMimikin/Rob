using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.EOS;

public class SetEOSProductUserIdMessage : Message
{
	private readonly IPrimitiveData<string> _productUserId;

	private readonly IPrimitiveData<string> _jwt;

	public string ProductUserId => null;

	public string JWT => null;

	public override string Type => null;

	public SetEOSProductUserIdMessage(string productUserId, string jwt)
	{
	}

	public SetEOSProductUserIdMessage()
	{
	}
}
