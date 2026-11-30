using Game.Battle.Role;
using Models.Models.BattleCharacter;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class CharacterRoleSwitchSoundUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _playerServerModel;

		private readonly CharacterRoleViewDescriptions _characterRoleViewDescriptions;

		private readonly GameObject[] _soundEmitters;

		private PlayerRoleDescription _playerRoleDescription;

		public CharacterRoleSwitchSoundUpdater(BattleCharacterModel playerServerModel, CharacterRoleViewDescriptions characterRoleViewDescriptions, params GameObject[] soundEmitters)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
