using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Battle;
using Models.References.WantedPoints;

namespace Models.ReferencesProject.Descriptions.WantedPoints
{
	public static class WantedPointsConfigs
	{
		[CompilerGenerated]
		private static readonly WantedPointsConfig _003CDefault_003Ek__BackingField;

		public static WantedPointsConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static WantedPointsConfig New(int maxPoints, int npcKillPoints, IReadOnlyDictionary<PlayerRoleDescription, int> pointsByKilledPlayersRoles, int killedByCopSalaryReward, float killedByCopEquipCostPercentReward, int arrestRobberReward, float arrestRobberCharacterCostModifier)
		{
			return null;
		}
	}
}
