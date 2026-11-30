using Models.Data.Party;

namespace Game.Global.Party
{
	public class PartyInviteModel
	{
		private readonly PartyInviteData _partyInviteData;

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public string Nickname
		{
			get
			{
				return null;
			}
		}

		public bool IsExist
		{
			get
			{
				return false;
			}
		}

		public PartyInviteModel(PartyInviteData partyInviteData)
		{
		}
	}
}
