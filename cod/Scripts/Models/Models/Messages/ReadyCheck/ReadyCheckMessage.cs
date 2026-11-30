using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Party;

namespace Models.Messages.ReadyCheck
{
	public abstract class ReadyCheckMessage : Message
	{
		private readonly IPrimitiveData<PartyReadyCheckStatusDescription> _status;

		public PartyReadyCheckStatusDescription Status
		{
			get
			{
				return null;
			}
		}

		protected ReadyCheckMessage(PartyReadyCheckStatusDescription status)
		{
		}

		protected ReadyCheckMessage()
		{
		}
	}
}
