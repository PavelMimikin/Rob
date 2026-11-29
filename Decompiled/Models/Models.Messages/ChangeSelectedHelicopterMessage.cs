using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages;

public class ChangeSelectedHelicopterMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter;

	public HelicopterDescription Helicopter => null;

	public override string Type => null;

	public ChangeSelectedHelicopterMessage(HelicopterDescription description)
	{
	}

	public ChangeSelectedHelicopterMessage()
	{
	}
}
