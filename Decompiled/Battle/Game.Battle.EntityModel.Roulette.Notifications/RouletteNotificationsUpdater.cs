using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Now;
using Game.Shared.Models;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette.Notifications;

public class RouletteNotificationsUpdater : IUpdater
{
	private readonly RouletteEntityModel _entityModel;

	private readonly BattleModel _battleModel;

	private readonly GlobalNotificationModel _globalNotificationModel;

	private readonly BattleUISoundModel _uiSoundModel;

	private readonly BattleScreenContent _battleScreenContent;

	private readonly RouletteViewDescriptions _viewDescriptions;

	private readonly INow _now;

	private RoulettePhaseDescription _wasPhase;

	private bool _isWinnerNumberShown;

	private readonly Dictionary<int, int> _rewardByCharacter;

	private readonly List<(int CharacterId, int Reward)> _winners;

	public RouletteNotificationsUpdater(RouletteEntityModel entityModel, BattleModel battleModel, GlobalNotificationModel globalNotificationModel, BattleScreenContent battleScreenContent, INow now)
	{
	}

	public void Update()
	{
	}

	private void TryShowWinningNumberNotification()
	{
	}

	private void TryShowRollPhaseNotification()
	{
	}

	private void TryShowRewardNotification()
	{
	}
}
