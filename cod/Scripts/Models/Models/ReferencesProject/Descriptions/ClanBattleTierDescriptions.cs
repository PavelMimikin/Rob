using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.ClanBattle;
using Models.ReferencesProject.Descriptions.ClanBattle;

namespace Models.ReferencesProject.Descriptions
{
	public static class ClanBattleTierDescriptions
	{
		private static readonly Enum<ClanBattleTierDescription> _enum;

		private static readonly ClanBattleTiersPhaseTimesPreset TiersPhaseTimesPreset;

		[CompilerGenerated]
		private static readonly ClanBattleTierDescription _003CTier1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattleTierDescription _003CTier2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattleTierDescription _003CTier3_003Ek__BackingField;

		public static ReadOnlyEnum<ClanBattleTierDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanBattleTierDescription Tier1
		{
			[CompilerGenerated]
			get
			{
				return _003CTier1_003Ek__BackingField;
			}
		}

		public static ClanBattleTierDescription Tier2
		{
			[CompilerGenerated]
			get
			{
				return _003CTier2_003Ek__BackingField;
			}
		}

		public static ClanBattleTierDescription Tier3
		{
			[CompilerGenerated]
			get
			{
				return _003CTier3_003Ek__BackingField;
			}
		}

		private static ClanBattleTierDescription New(string id, ClanBattleCompetitorsTeamsSizeDescription teamsSize, ClanBattlePhaseTimesConfig phaseTimesConfig)
		{
			return null;
		}
	}
}
