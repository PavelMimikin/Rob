using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Player;
using IK;
using Models.Models.BattleCharacter;
using Models.Models.PrimitiveModel;
using Models.References;

namespace Game.Battle.Entities.Player.Shoot.Updaters
{
	public class PlayerCameraShotAnimationUpdater : IUpdater
	{
		private readonly CharacterFireModel _fireModel;

		private readonly CharacterAimingModel _aimingModel;

		private readonly AnimationIKView _cameraAnimation;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		public PlayerCameraShotAnimationUpdater(PlayerClientModel playerClientModel, BattleCharacterModel battleCharacterModel, AnimationIKView cameraAnimation, SelectedWeaponModel selectedWeaponModel)
		{
		}

		public void Update()
		{
		}
	}
}
