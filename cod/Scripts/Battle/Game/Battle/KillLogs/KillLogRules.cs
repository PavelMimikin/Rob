using System;
using Game.Global;
using Game.Global.UserColor;
using Models.ClientNotification;
using UnityEngine;

namespace Game.Battle.KillLogs
{
	public static class KillLogRules
	{
		public static KillLogsModel.KillLog GetKillLog(GlobalModel globalModel, BattleModel battleModel, UserColorViewDescriptions userColorViewDescriptions, BattleScreenContent battleScreenContent, ClientNotification.KillLog notification)
		{
			return null;
		}

		private static string GetNickname(BattleScreenContent battleScreenContent, bool isDangerous, string name, string clanTag)
		{
			return null;
		}

		private static ValueTuple<Sprite, KillLogIconSize> GetIcon(BattleScreenContent battleScreenContent, ClientNotification.KillLog notification)
		{
			return default(ValueTuple<Sprite, KillLogIconSize>);
		}
	}
}
