using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class AckReliableNotificationMessage : Message
{
	private readonly IPrimitiveData<ReliableNotificationDescription> _notification;

	public ReliableNotificationDescription Notification => null;

	public override string Type => null;

	public AckReliableNotificationMessage(ReliableNotificationDescription notification)
	{
	}

	public AckReliableNotificationMessage()
	{
	}
}
