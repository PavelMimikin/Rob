using System.Collections.Generic;
using Models.References.Battle;
using Models.References.WantedPoints;

namespace Models.ReferencesProject.Descriptions.WantedPoints;

public static class WantedPointsConfigs
{
	public static WantedPointsConfig Default { get; }

	private static WantedPointsConfig New(int maxPoints, int npcKillPoints, IReadOnlyDictionary<PlayerRoleDescription, int> pointsByKilledPlayersRoles, int killedByCopSalaryReward, float killedByCopEquipCostPercentReward, int arrestRobberReward, float arrestRobberCharacterCostModifier)
	{
		return null;
	}
}
