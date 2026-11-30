using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Location;

namespace Models.Messages.Party
{
	public class StartPartyRobberyMessage : Message
	{
		private readonly IPrimitiveData<LocationDescription> _description;

		public LocationDescription Description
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

		public StartPartyRobberyMessage(LocationDescription description)
		{
		}

		public StartPartyRobberyMessage()
		{
		}
	}
}
