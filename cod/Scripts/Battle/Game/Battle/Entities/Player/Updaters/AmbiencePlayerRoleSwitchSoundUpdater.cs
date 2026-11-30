using Core.Updater;
using Game.Battle.Role;
using Models.Models.BattleCharacter;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class AmbiencePlayerRoleSwitchSoundUpdater : IUpdater
	{
		private readonly BattleCharacterModel _playerServerModel;

		private readonly CharacterRoleViewDescriptions _characterRoleViewDescriptions;

		private readonly GameObject _soundEmitter;

		private PlayerRoleDescription _playerRoleDescription;

		public AmbiencePlayerRoleSwitchSoundUpdater(BattleCharacterModel playerServerModel, CharacterRoleViewDescriptions characterRoleViewDescriptions, GameObject soundEmitter)
		{
		}

		public void Update()
		{
		}
	}
}
