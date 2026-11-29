using System.Collections.Generic;
using Game.Shared.Models;

namespace Game.Battle.EntityModel.Roulette.Notifications;

public static class RouletteNotificationRules
{
	public static void SendWinningNumberNotification(int winningNumber, GlobalNotificationModel globalNotificationModel, BattleModel battleModel)
	{
	}

	public static void SendWinnersNotification(IReadOnlyCollection<(int CharacterId, int Reward)> winners, GlobalNotificationModel globalNotificationModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
	{
	}
}
