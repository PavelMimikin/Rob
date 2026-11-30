using AK.Wwise;
using ClientCore.Time;
using Core;
using Core.Updater;
using Game.Battle.Ui;
using Models.Models.PrimitiveModel;
using UnityEngine;

namespace Game.Battle.Player
{
	public class AimByKillUpdater : IUpdater
	{
		private const int _maxDelay = 500;

		private readonly int _maxTicksDelay;

		private readonly TimeModel _time;

		private readonly IPrimitiveModel<int> _lastKillTickIndexModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly AimPointerView _aimPointerView;

		private int _lastKillTickIndex;

		public AimByKillUpdater(TimeModel time, IPrimitiveModel<int> lastKillTickIndexModel, GameObject soundEmitter, Event soundEvent, AimPointerView aimPointerView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
