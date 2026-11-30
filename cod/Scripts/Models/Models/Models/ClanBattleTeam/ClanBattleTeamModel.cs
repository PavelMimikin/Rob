using System.Runtime.CompilerServices;
using Models.Data;
using Models.Data.Clan;
using Models.Models.ClanBattleMembers;
using Models.References.Clan;

namespace Models.Models.ClanBattleTeam
{
	public class ClanBattleTeamModel
	{
		private readonly ClanBattleTeamData _data;

		[CompilerGenerated]
		private readonly ClanBattleMembersModel _003CClanBattleMembersModel_003Ek__BackingField;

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

		public ClanBattleMembersModel ClanBattleMembersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleMembersModel_003Ek__BackingField;
			}
		}

		public ClanBattleTeamModel(ClanBattleTeamData data, ClanBattleTeamPositionsData clanBattleTeamPositionsData)
		{
		}

		public void Set(string clanId, string clanName, string clanTag, ClanEmblemDescription clanEmblemDescription)
		{
		}
	}
}
