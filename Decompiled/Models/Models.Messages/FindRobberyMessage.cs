using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Location;

namespace Models.Messages;

public class FindRobberyMessage : Message
{
	private readonly IPrimitiveData<LocationDescription> _description;

	public LocationDescription Description => null;

	public override string Type => null;

	public FindRobberyMessage(LocationDescription description)
	{
	}

	public FindRobberyMessage()
	{
	}
}
