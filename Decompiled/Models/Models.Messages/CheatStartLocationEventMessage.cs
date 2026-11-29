using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class CheatStartLocationEventMessage : Message
{
	private readonly IPrimitiveData<LocationEventDescription> _locationEventDescription;

	public LocationEventDescription RequestedLocationEvent => null;

	public override string Type => null;

	public CheatStartLocationEventMessage(LocationEventDescription locationEventDescription)
	{
	}

	public CheatStartLocationEventMessage()
	{
	}
}
