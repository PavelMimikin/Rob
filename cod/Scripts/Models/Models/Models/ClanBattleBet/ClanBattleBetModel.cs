using System.Runtime.CompilerServices;
using Models.Data.Clan;
using Models.References.Clan;

namespace Models.Models.ClanBattleBet
{
	public class ClanBattleBetModel<T>
	{
		private readonly ClanBattleBetData _data;

		[CompilerGenerated]
		private readonly T _003CDescription_003Ek__BackingField;

		public T Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsActive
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

		public ClanEmblemDescription Emblem
		{
			get
			{
				return null;
			}
		}

		public int StartOffsetIndex
		{
			get
			{
				return 0;
			}
		}

		public int Amount
		{
			get
			{
				return 0;
			}
		}

		public ClanBattleBetModel(T description, ClanBattleBetData data)
		{
		}

		public void Set(int periodIndex, string clanId, string clanName, string clanTag, ClanEmblemDescription emblem, int startOffsetIndex, int amount)
		{
		}

		public void Unset()
		{
		}

		private void Set(bool isActive, int periodIndex, string clanId, string clanName, string clanTag, ClanEmblemDescription emblem, int startOffsetIndex, int amount)
		{
		}
	}
}
