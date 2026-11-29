using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages;

public class CheatUnlockHelicopterMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _description;

	public HelicopterDescription Description => null;

	public override string Type => null;

	public CheatUnlockHelicopterMessage(HelicopterDescription description)
	{
	}

	public CheatUnlockHelicopterMessage()
	{
	}
}
