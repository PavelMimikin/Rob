using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleTierDescription : MyEnumItem
{
	public Func<ClanBattleCompetitorsTeamsSizeDescription> TeamSizeFunc { get; }

	public ClanBattleCompetitorsTeamsSizeDescription TeamSize => null;

	public ClanBattlePhaseTimesConfig PhaseTimesConfig { get; }

	public ClanBattleTierDescription(string id, int index, Func<ClanBattleCompetitorsTeamsSizeDescription> teamSizeFunc, ClanBattlePhaseTimesConfig phaseTimesConfig)
		: base(null, 0)
	{
	}
}
