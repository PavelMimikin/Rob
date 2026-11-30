using AK.Wwise;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Ui.Alarm;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Battle
{
	public class BattleToMainMenuViewUpdater : IUpdater
	{
		private readonly DeferredAlarmView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GameObject _soundEmitter;

		private readonly LocalizationKeys _localizationKeys;

		private readonly Event _mainMenuTransitionSound;

		private bool _wasActive;

		public BattleToMainMenuViewUpdater(BattleScreenContent content, Transform topDialogParent, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, GameObject soundEmitter, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
