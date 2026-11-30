using AK.Wwise;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Sounds;
using Game.Battle.Ui.Alarm;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class DeferredAlarmUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Event _alarmTimerAbortion;

		private readonly GameObject _soundEmitter;

		private readonly DeferredAlarmView _view;

		private readonly Event _alarmTimerStart;

		private readonly Event _alarmTimerTick;

		private readonly Event _alarmTimerEnd;

		private readonly RTPC _alarmCountdown;

		private readonly INow _now;

		private long _timeLeft;

		private bool _isActive;

		public DeferredAlarmUpdater(IBattleEntitiesModel battleEntitiesModel, DeferredAlarmView view, INow now, GameObject soundEmitter, BattleUISoundsViewDescription soundsDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private float RoundF(float time)
		{
			return 0f;
		}
	}
}
