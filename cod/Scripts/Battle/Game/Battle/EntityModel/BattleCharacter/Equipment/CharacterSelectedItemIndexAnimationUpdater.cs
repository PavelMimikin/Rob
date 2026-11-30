using Game.Battle.EntityModel.Player.Weapon;
using Game.Global.Inventory;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class CharacterSelectedItemIndexAnimationUpdater : LODUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly InventoryItemViewDescriptions _viewDescriptions;

		private readonly SelectedItemModel _selectedItemModel;

		private InventoryItemDescription _item;

		public CharacterSelectedItemIndexAnimationUpdater(CharacterAnimationView animationView, InventoryItemViewDescriptions viewDescriptions, SelectedItemModel selectedItemModel)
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

		private int GetIndex(InventoryItemDescription item)
		{
			return 0;
		}
	}
}
