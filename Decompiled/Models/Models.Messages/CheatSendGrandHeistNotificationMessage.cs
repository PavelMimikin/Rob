using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.GrandHeist;

namespace Models.Messages;

public class CheatSendGrandHeistNotificationMessage : Message
{
	private readonly IPrimitiveData<GrandHeistDescription> _grandHeist;

	public GrandHeistDescription GrandHeist => null;

	public override string Type => null;

	public CheatSendGrandHeistNotificationMessage(GrandHeistDescription grandHeist)
	{
	}

	public CheatSendGrandHeistNotificationMessage()
	{
	}
}
