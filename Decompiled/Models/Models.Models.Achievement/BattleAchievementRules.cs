using System.Collections.Generic;
using Framework.Replication.EnumItem;
using Models.ClientNotification.ClientNotificationsCollection;
using Models.References.Achievement;

namespace Models.Models.Achievement;

public static class BattleAchievementRules
{
	public static (bool, List<IEnumItem>) IncrementAchievementProgressIfIncomplete(AchievementDescription achievement, int amount, AchievementsModel achievementsModel, AchievementAwardsModel achievementAwardsModel, IClientNotificationsCollection characterNotifications)
	{
		return default;
	}
}
