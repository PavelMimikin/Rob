using Models.References.Party;

namespace Models.Messages.ReadyCheck
{
	public class ReadyCheckPartyMessage : ReadyCheckMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public ReadyCheckPartyMessage(PartyReadyCheckStatusDescription status)
			: base(null)
		{
		}

		public ReadyCheckPartyMessage()
			: base(null)
		{
		}
	}
}
