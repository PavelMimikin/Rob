using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Party
{
	public class DeclinePartyMessage : Message
	{
		private readonly IPrimitiveData<string> _partyId;

		public string PartyId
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

		public DeclinePartyMessage(string partyId)
		{
		}

		public DeclinePartyMessage()
		{
		}
	}
}
