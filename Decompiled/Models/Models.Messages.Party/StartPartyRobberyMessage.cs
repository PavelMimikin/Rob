using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Location;

namespace Models.Messages.Party;

public class StartPartyRobberyMessage : Message
{
	private readonly IPrimitiveData<LocationDescription> _description;

	public LocationDescription Description => null;

	public override string Type => null;

	public StartPartyRobberyMessage(LocationDescription description)
	{
	}

	public StartPartyRobberyMessage()
	{
	}
}
