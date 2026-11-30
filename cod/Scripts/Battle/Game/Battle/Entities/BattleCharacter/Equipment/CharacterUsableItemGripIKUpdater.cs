using Game.Battle.EntityModel.BattleCharacter.Customize;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.UsableItem;
using IK;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Knockdown;
using Models.References.Inventory;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterUsableItemGripIKUpdater : LODUpdater
	{
		private readonly UsableItemViewDescriptions _viewDescriptions;

		private readonly SelectedItemModel _selectedItem;

		private readonly PoseIKView _rightWristPose;

		private readonly PoseIKView _leftWristPost;

		private readonly CharacterSexModel _sex;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly KnockdownModel _knockdownModel;

		private UsableItemDescription _oldItem;

		private bool _isEnable;

		private bool _isAvailable;

		public CharacterUsableItemGripIKUpdater(UsableItemViewDescriptions viewDescriptions, SelectedItemModel selectedItem, CharacterWithWeaponAnimationView animationView, CharacterSexModel sex, IBattleCharacterStateModel stateModel, KnockdownModel knockdownModel)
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

		private UsableItemDescription GetCurrentItem()
		{
			return null;
		}
	}
}
