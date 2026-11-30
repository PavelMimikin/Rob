using Game.Battle.EntityModel.Player.Weapon;
using Models.Models.BattleCharacterStateModel;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class CharacterTakeItemAnimationUpdater : LODUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly SelectedItemModel _selectedItemModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private SelectedItemModel.State _oldState;

		private InventoryItemDescription _oldItem;

		public CharacterTakeItemAnimationUpdater(CharacterAnimationView animationView, SelectedItemModel selectedItemModel, IBattleCharacterStateModel stateModel)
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
