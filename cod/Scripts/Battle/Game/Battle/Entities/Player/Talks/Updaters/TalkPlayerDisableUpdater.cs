using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global;
using Game.Shared.Models;
using JetBrains.Annotations;
using Models.Models.VigilantNpc;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	public class TalkPlayerDisableUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TalkDialogModel _talkDialogModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		[CanBeNull]
		private readonly VigilantNpcModel _vigilantNpcModel;

		private int _health;

		private bool _closing;

		internal TalkPlayerDisableUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}

		private bool NpcDisabled([CanBeNull] VigilantNpcModel vigilantNpcModel)
		{
			return false;
		}

		private void CloseWithNotification(LocalizedString localizedString)
		{
		}
	}
}
