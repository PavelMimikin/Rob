using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Location;

namespace Models.Messages
{
	public class FindRobberyMessage : Message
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

		public FindRobberyMessage(LocationDescription description)
		{
		}

		public FindRobberyMessage()
		{
		}
	}
}
