using JetBrains.Annotations;
using Models.References.SecurityAlarm;

namespace Game.Battle.Entities.SecurityAlarm
{
	public static class SecurityAlarmRule
	{
		public static bool AlarmEnabled(IBattleEntitiesModel battleEntitiesModel, [CanBeNull] LocationSecurityAlarmDescription description)
		{
			return false;
		}
	}
}
