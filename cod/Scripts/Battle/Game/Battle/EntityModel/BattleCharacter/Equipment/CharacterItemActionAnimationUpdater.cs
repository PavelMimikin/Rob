using Game.Battle.Entities.BattleCharacter.Equipment;
using Models.Models.ItemActionProcess;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class CharacterItemActionAnimationUpdater : LODUpdater
	{
		private readonly CharacterAnimationView _animationView;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly CharacterUseItemModel _useItemModel;

		private bool _isInCast;

		public CharacterItemActionAnimationUpdater(CharacterAnimationView animationView, ItemActionProcessModel itemActionProcessModel, CharacterUseItemModel useItemModel)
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
