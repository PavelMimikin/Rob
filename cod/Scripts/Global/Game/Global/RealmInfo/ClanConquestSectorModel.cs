using System.Runtime.CompilerServices;
using Models.Data.RealmInfo.ClanConquestSectors;
using Models.References.Clan;

namespace Game.Global.RealmInfo
{
	[IsReadOnly]
	public struct ClanConquestSectorModel
	{
		private readonly RealmClanConquestSectorData _data;

		public bool HasClan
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

		public string ClanTag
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

		public ClanEmblemDescription Emblem
		{
			get
			{
				return null;
			}
		}

		public int ClanBattleStartOffsetIndex
		{
			get
			{
				return 0;
			}
		}

		public ClanConquestSectorModel(RealmClanConquestSectorData data)
		{
			_data = null;
		}
	}
}
