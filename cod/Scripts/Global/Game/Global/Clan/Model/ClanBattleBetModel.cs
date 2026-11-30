using Models.Data.Clan;

namespace Game.Global.Clan.Model
{
	public class ClanBattleBetModel
	{
		private readonly ClanBattleBetData _data;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public bool HasClan
		{
			get
			{
				return false;
			}
		}

		public int PeriodIndex
		{
			get
			{
				return 0;
			}
		}

		public int StartOffsetIndex
		{
			get
			{
				return 0;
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

		public string ClanTag
		{
			get
			{
				return null;
			}
		}

		public int Amount
		{
			get
			{
				return 0;
			}
		}

		public ClanBattleBetModel(ClanBattleBetData data)
		{
		}
	}
}
