using AK.Wwise;
using ClientCore.Time;
using Core;
using Core.Updater;
using Models.Models.PrimitiveModel;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerEntityKnockoutSoundUpdater : IUpdater
	{
		private const int _maxDelay = 500;

		private readonly IPrimitiveModel<int> _lastKnockoutTickIndexModel;

		private readonly TimeModel _time;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly int _maxTicksDelay;

		private int _lastKnockoutTickIndex;

		public PlayerEntityKnockoutSoundUpdater(IRegisterDisposable registerDisposable, IPrimitiveModel<int> lastKnockoutTickIndexModel, TimeModel time, GameObject soundEmitter, Event soundEvent)
		{
		}

		public void Update()
		{
		}
	}
}
