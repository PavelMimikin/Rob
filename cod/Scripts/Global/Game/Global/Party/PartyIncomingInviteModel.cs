using Models.Data.Party;

namespace Game.Global.Party
{
	public class PartyIncomingInviteModel
	{
		private readonly UserPartyInviteData _userPartyInviteData;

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

		public string PartyId
		{
			get
			{
				return null;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public string ClanTag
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

		public PartyIncomingInviteModel(UserPartyInviteData userPartyInviteData)
		{
		}
	}
}
