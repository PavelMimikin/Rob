using Core;
using Core.Updater;
using Game.Global.Settings;
using Models.References.Radio;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Radio
{
	public class RadioUpdater : IUpdater
	{
		private enum RadioState
		{
			Play = 0,
			NextTrack = 1,
			Pause = 2
		}

		private readonly GameObject _soundEmitter;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly RadioStationViewDescriptions _viewDescriptions;

		private readonly StateElementBase _radioState;

		private readonly RadioNotificationView _radioNotificationView;

		private readonly IScheduler _scheduler;

		private readonly IChangeBufferValue<bool> _streamerMode;

		private RadioStationDescription _currentRadioStationDescription;

		public RadioUpdater(GameObject soundEmitter, IBattleEntitiesModel battleEntitiesModel, RadioNotificationView radioNotificationView, RadioStationViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, StateElementBase radioState, IScheduler scheduler, IChangeBufferValue<bool> streamerMode)
		{
		}

		private void StopRadio()
		{
		}

		public void Update()
		{
		}

		private void DisableRadio()
		{
		}

		private void UpdateState(RadioStationDescription radioStationDescription)
		{
		}
	}
}
