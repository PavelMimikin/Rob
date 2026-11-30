using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class ClanBattleTierDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<ClanBattleCompetitorsTeamsSizeDescription> _003CTeamSizeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattlePhaseTimesConfig _003CPhaseTimesConfig_003Ek__BackingField;

		public Func<ClanBattleCompetitorsTeamsSizeDescription> TeamSizeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTeamSizeFunc_003Ek__BackingField;
			}
		}

		public ClanBattleCompetitorsTeamsSizeDescription TeamSize
		{
			get
			{
				return null;
			}
		}

		public ClanBattlePhaseTimesConfig PhaseTimesConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPhaseTimesConfig_003Ek__BackingField;
			}
		}

		public ClanBattleTierDescription(string id, int index, Func<ClanBattleCompetitorsTeamsSizeDescription> teamSizeFunc, ClanBattlePhaseTimesConfig phaseTimesConfig)
			: base(null, 0)
		{
		}
	}
}
