using Game.Battle.Inventory;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class SingleUseItem
	{
		private readonly BattleCharacterModel _battleCharacterModel;

		public SingleUseItem(BattleCharacterModel battleCharacterModel)
		{
		}

		public bool CheckUseItemContext(IItemMoveContext from)
		{
			return false;
		}

		public bool CheckRequirement(IItemMoveContext itemContext, long now)
		{
			return false;
		}
	}
}
