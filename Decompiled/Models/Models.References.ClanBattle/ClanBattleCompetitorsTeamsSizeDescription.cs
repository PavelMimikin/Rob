using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleCompetitorsTeamsSizeDescription : EnumItem
{
	public int AttackersTeamCapacity { get; }

	public int DefendersTeamCapacity { get; }

	public ClanBattleCompetitorsTeamsSizeDescription(string id, int index, int attackersTeamCapacity, int defendersTeamCapacity)
		: base(null, 0)
	{
	}
}
