using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Shared.Models;

namespace Game.Battle.EntityModel.Roulette.Notifications
{
	public static class RouletteNotificationRules
	{
		public static void SendWinningNumberNotification(int winningNumber, GlobalNotificationModel globalNotificationModel, BattleModel battleModel)
		{
		}

		public static void SendWinnersNotification([TupleElementNames(new string[] { "CharacterId", "Reward" })] IReadOnlyCollection<ValueTuple<int, int>> winners, GlobalNotificationModel globalNotificationModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
		{
		}
	}
}
