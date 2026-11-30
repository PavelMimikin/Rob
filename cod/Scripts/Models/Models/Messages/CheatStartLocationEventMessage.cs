using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages
{
	public class CheatStartLocationEventMessage : Message
	{
		private readonly IPrimitiveData<LocationEventDescription> _locationEventDescription;

		public LocationEventDescription RequestedLocationEvent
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

		public CheatStartLocationEventMessage(LocationEventDescription locationEventDescription)
		{
		}

		public CheatStartLocationEventMessage()
		{
		}
	}
}
