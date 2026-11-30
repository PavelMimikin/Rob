using AK.Wwise;
using Core;
using Core.Updater;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerDeathSoundUpdater : IUpdater
	{
		private readonly IBattleCharacterStateModel _stateModel;

		private bool _isInit;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private BattleCharacterState _previousState;

		public PlayerDeathSoundUpdater(bool isInstant, GameObject soundEmitter, Event soundEvent, IBattleCharacterStateModel stateModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
