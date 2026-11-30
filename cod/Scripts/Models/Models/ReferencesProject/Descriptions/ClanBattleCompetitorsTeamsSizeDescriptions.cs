using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.ClanBattle;

namespace Models.ReferencesProject.Descriptions
{
	public static class ClanBattleCompetitorsTeamsSizeDescriptions
	{
		private static readonly Enum<ClanBattleCompetitorsTeamsSizeDescription> _enum;

		[CompilerGenerated]
		private static readonly ClanBattleCompetitorsTeamsSizeDescription _003CTeam_3v3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattleCompetitorsTeamsSizeDescription _003CTeam_6v6_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattleCompetitorsTeamsSizeDescription _003CTeam_12v12_003Ek__BackingField;

		public static ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanBattleCompetitorsTeamsSizeDescription Team_3v3
		{
			[CompilerGenerated]
			get
			{
				return _003CTeam_3v3_003Ek__BackingField;
			}
		}

		public static ClanBattleCompetitorsTeamsSizeDescription Team_6v6
		{
			[CompilerGenerated]
			get
			{
				return _003CTeam_6v6_003Ek__BackingField;
			}
		}

		public static ClanBattleCompetitorsTeamsSizeDescription Team_12v12
		{
			[CompilerGenerated]
			get
			{
				return _003CTeam_12v12_003Ek__BackingField;
			}
		}

		private static ClanBattleCompetitorsTeamsSizeDescription New(string id, int attackersTeamCapacity, int defendersTeamCapacity)
		{
			return null;
		}
	}
}
