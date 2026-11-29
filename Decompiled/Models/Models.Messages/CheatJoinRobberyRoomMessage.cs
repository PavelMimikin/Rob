using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Location;

namespace Models.Messages;

public class CheatJoinRobberyRoomMessage : Message
{
	private readonly IPrimitiveData<string> _roomId;

	private readonly IPrimitiveData<LocationDescription> _location;

	public string RoomId => null;

	public LocationDescription Location => null;

	public override string Type => null;

	public CheatJoinRobberyRoomMessage(string roomId, LocationDescription location)
	{
	}

	public CheatJoinRobberyRoomMessage()
	{
	}
}
