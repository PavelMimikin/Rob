using Models.Data.Clan;

namespace Game.Global.Clan.Model
{
	public class UserClanRequestModel
	{
		private readonly RegionUserClanRequestData _data;

		public string ClanId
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

		public UserClanRequestModel(RegionUserClanRequestData data)
		{
		}
	}
}
