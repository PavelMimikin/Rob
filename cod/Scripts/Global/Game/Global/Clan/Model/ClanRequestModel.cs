using Models.Data.Clan;

namespace Game.Global.Clan.Model
{
	public class ClanRequestModel
	{
		private ClanRequestData _data;

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public string Name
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

		public bool HasRequest
		{
			get
			{
				return false;
			}
		}

		public ClanRequestModel(ClanRequestData data)
		{
		}

		public void Set(ClanRequestData data)
		{
		}
	}
}
