using System;
using System.Collections.Generic;
using Models.References.Battle;
using References.Attributes;

namespace Models.References.WantedPoints;

[BinarySerializable]
public class WantedPointsConfig
{
	public int MaxPoints { get; }

	public int NpcKillPoints { get; }

	public Lazy<IReadOnlyDictionary<PlayerRoleDescription, int>> PointsByKilledPlayersRolesLazy { get; }

	public IReadOnlyDictionary<PlayerRoleDescription, int> PointsByKilledPlayersRoles => null;

	public int KilledByCopSalaryReward { get; }

	public float KilledByCopEquipCostPercentReward { get; }

	public int ArrestRobberReward { get; }

	public float ArrestRobberCharacterCostModifier { get; }

	public WantedPointsConfig(int maxPoints, int npcKillPoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, int>> pointsByKilledPlayersRolesLazy, int killedByCopSalaryReward, float killedByCopEquipCostPercentReward, int arrestRobberReward, float arrestRobberCharacterCostModifier)
	{
	}
}
