using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Location;

namespace Models.Messages
{
	public class CheatJoinRobberyRoomMessage : Message
	{
		private readonly IPrimitiveData<string> _roomId;

		private readonly IPrimitiveData<LocationDescription> _location;

		public string RoomId
		{
			get
			{
				return null;
			}
		}

		public LocationDescription Location
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatJoinRobberyRoomMessage(string roomId, LocationDescription location)
		{
		}

		public CheatJoinRobberyRoomMessage()
		{
		}
	}
}
