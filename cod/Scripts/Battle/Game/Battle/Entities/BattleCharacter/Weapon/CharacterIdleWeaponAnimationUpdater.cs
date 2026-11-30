using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Reloading;
using Game.Battle.EntityModel.Player.Weapon;
using IK;
using Models.Models.Armed;
using Models.Models.BattleCharacter;
using Models.Models.BreakeColliderModel;
using Models.Models.Emotion;
using Models.Models.InVehicle;
using Models.Models.MeleeAttack;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class CharacterIdleWeaponAnimationUpdater : LODUpdater
	{
		private readonly AnimationIKView _idleAnimation;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly ArmedModel _armedModel;

		private readonly SelectedItemModel _selectedItem;

		private readonly CharacterReloadingModel _reloading;

		private readonly MeleeAttackModel _meleeAttack;

		private readonly BreakColliderModel _breakCollider;

		private readonly InVehicleModel _inVehicleModel;

		private readonly EmotionModel _emotionModel;

		private readonly AnimationStateAssistant _animStateAssistant;

		public CharacterIdleWeaponAnimationUpdater(AnimationIKView idleAnimation, SelectedWeaponModel selectedWeaponModel, BattleCharacterModel battleCharacterModel, CharacterClientModel characterClientModel, AnimationStateAssistant animStateAssistant)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private bool ValidateTakingState()
		{
			return false;
		}

		private bool ValidateReloadingState()
		{
			return false;
		}

		private bool ValidateMeleeAttack()
		{
			return false;
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
