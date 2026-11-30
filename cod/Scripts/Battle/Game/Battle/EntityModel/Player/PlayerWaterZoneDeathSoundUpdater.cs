using AK.Wwise;
using Core;
using Core.Updater;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterDeath;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerWaterZoneDeathSoundUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly CharacterDeathModel _deathModel;

		private BattleCharacterState _state;

		public PlayerWaterZoneDeathSoundUpdater(BattleModel battleModel, IBattleCharacterStateModel stateModel, GameObject soundEmitter, Event soundEvent, CharacterDeathModel deathModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
