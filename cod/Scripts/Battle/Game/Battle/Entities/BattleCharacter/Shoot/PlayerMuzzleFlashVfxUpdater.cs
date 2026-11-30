using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Player;
using Game.Battle.ParticleUtility;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class PlayerMuzzleFlashVfxUpdater : IUpdater
	{
		private readonly CharacterClientModel _clientModel;

		private readonly BattleCharacterModel _serverModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly ParticleSpawnerLate _particleSpawnerLate;

		public PlayerMuzzleFlashVfxUpdater(PlayerClientModel clientModel, BattleCharacterModel serverModel, SelectedWeaponModel selectedWeaponModel, ParticleSpawnerLate particleSpawnerLate)
		{
		}

		public void Update()
		{
		}
	}
}
