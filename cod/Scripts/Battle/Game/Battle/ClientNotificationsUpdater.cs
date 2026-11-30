using System.Collections.Generic;
using ClientCore.UpdatedEntitiesModel;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.DetentionPoints;
using Game.Battle.EntityModel.Roulette;
using Game.Common;
using Game.Global;
using Game.Global.Chat;
using Game.Global.PlayerPrefsFile;
using Game.Global.UserColor;
using Models.ClientNotification;

namespace Game.Battle
{
	public class ClientNotificationsUpdater : IUpdater
	{
		private readonly List<ClientNotification> _notifications;

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly UserColorViewDescriptions _userColorViewDescriptions;

		private readonly BattleModel _battleModel;

		private readonly IUpdatedEntitiesModel _updatedEntitiesModel;

		private readonly INow _now;

		private readonly NotificationKeys _notificationKeys;

		private readonly ChatLocalization _chatLocalization;

		private readonly NotificationError _notificationError;

		private readonly RouletteViewDescriptions _rouletteViewDescriptions;

		private readonly DetentionPointsActionTypeViewDescriptions _detentionPointsActionTypeViewDescriptions;

		private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel;

		public ClientNotificationsUpdater(List<ClientNotification> notifications, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, BattleModel battleModel, IUpdatedEntitiesModel updatedEntitiesModel, INow now)
		{
		}

		public void Update()
		{
		}

		private bool IsHandledByRouletteView(int rouletteEntityId)
		{
			return false;
		}
	}
}
