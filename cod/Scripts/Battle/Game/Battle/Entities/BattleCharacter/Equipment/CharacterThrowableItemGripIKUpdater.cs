using Game.Battle.EntityModel.BattleCharacter.Customize;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.ThrowableItem;
using IK;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;
using Models.References.Inventory;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterThrowableItemGripIKUpdater : LODUpdater
	{
		private readonly ThrowableItemViewDescriptions _viewDescriptions;

		private readonly SelectedItemModel _selectedItem;

		private readonly PoseIKView _rightWristPose;

		private readonly CharacterSexModel _sex;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly KnockdownModel _knockdownModel;

		private ThrowableItemDescription _oldItem;

		private readonly PoseIKView _leftWristPost;

		public CharacterThrowableItemGripIKUpdater(ThrowableItemViewDescriptions viewDescriptions, SelectedItemModel selectedItem, CharacterWithWeaponAnimationView animationView, CharacterSexModel sex, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel)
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

		private ThrowableItemDescription GetCurrentItem()
		{
			return null;
		}
	}
}
