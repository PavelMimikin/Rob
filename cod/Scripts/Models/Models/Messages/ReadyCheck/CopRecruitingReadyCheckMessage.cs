using Models.References.Party;

namespace Models.Messages.ReadyCheck
{
	public class CopRecruitingReadyCheckMessage : ReadyCheckMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CopRecruitingReadyCheckMessage(PartyReadyCheckStatusDescription status)
			: base(null)
		{
		}

		public CopRecruitingReadyCheckMessage()
			: base(null)
		{
		}
	}
}
