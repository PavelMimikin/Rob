using Core.Updater;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerStateSwitchUpdater : IUpdater
	{
		private readonly BattleCharacterModel _playerServerModel;

		private readonly PlayerStateViewDescriptions _playerStateViewDescriptions;

		private readonly GameObject _soundEmitter;

		private BattleCharacterState _playerState;

		public PlayerStateSwitchUpdater(BattleCharacterModel playerServerModel, PlayerStateViewDescriptions playerStateViewDescriptions, GameObject soundEmitter)
		{
		}

		public void Update()
		{
		}
	}
}
