using AK.Wwise;
using ClientCore.Time;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.GrenadeExplosion;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BlindedState;
using UnityEngine;

namespace Game.Battle.Blind
{
	public class BlindViewUpdater : IUpdater
	{
		private readonly BlindedStateModel _blindedStateModel;

		private readonly GrenadesExplosionsModel _explosionsModel;

		private readonly IBattleCharacterStateModel _battleCharacterStateModel;

		private readonly TimeModel _time;

		private readonly Event _blindEvent;

		private readonly GameObject _soundEmitter;

		private readonly INow _now;

		private readonly BlindedEffectViewDescriptions _effectViewDescriptions;

		private readonly Camera _camera;

		private bool _wasBlind;

		private Vector2 _flashExplosionNormalizedScreenUv;

		private long _lastBlindedStartTick;

		private float _frontMaskOpacity;

		private bool _isBlindedSeveralTimes;

		public BlindViewUpdater(BlindedStateModel blindedStateModel, GrenadesExplosionsModel explosionsModel, IBattleCharacterStateModel battleCharacterStateModel, TimeModel time, BlindedEffectViewDescriptions effectViewDescriptions, Event blindEvent, GameObject soundEmitter, Camera camera, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateLastExplosionPosition()
		{
		}

		private float GetProgress()
		{
			return 0f;
		}
	}
}
