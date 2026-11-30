using System.Runtime.CompilerServices;
using Models.Data.Clan;
using Models.References.Clan;

namespace Models.Models.ClanBattleAppointment
{
	public class ClanBattleAppointmentModel<T>
	{
		private readonly ClanBattleAppointmentData _data;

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

		public bool HasAppointment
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

		public bool IsDefender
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

		public string ClanTag
		{
			get
			{
				return null;
			}
		}

		public ClanEmblemDescription ClanEmblem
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

		public ClanBattleAppointmentModel(T description, ClanBattleAppointmentData data)
		{
		}

		public void Set(int periodIndex, bool isDefender, string clanId, string clanName, string clanTag, ClanEmblemDescription clanEmblem, int startOffsetIndex)
		{
		}

		public void Unset()
		{
		}
	}
}
