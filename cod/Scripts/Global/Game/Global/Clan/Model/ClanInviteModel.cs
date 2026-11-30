using Models.Data.Clan;
using Models.References.Clan;

namespace Game.Global.Clan.Model
{
	public class ClanInviteModel
	{
		private readonly RegionUserClanInviteData _data;

		public bool HasInvite
		{
			get
			{
				return false;
			}
		}

		public string ClanId
		{
			get
			{
				return null;
			}
		}

		public string ClanName
		{
			get
			{
				return null;
			}
		}

		public string Tag
		{
			get
			{
				return null;
			}
		}

		public ClanEmblemDescription Emblem
		{
			get
			{
				return null;
			}
		}

		public string UserName
		{
			get
			{
				return null;
			}
		}

		public long ExpirationTs
		{
			get
			{
				return 0L;
			}
		}

		public ClanInviteModel(RegionUserClanInviteData data)
		{
		}
	}
}
