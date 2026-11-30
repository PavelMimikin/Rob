using Framework.Core.Now;
using Game.Battle.Inventory;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class UseReloadWeapon
	{
		private readonly INow _now;

		private readonly BattleCharacterModel _battleCharacterModel;

		public UseReloadWeapon(INow now, BattleCharacterModel battleCharacterModel)
		{
		}

		public bool CheckContext(IItemMoveContext from, IItemMoveContext to)
		{
			return false;
		}

		public bool CheckRequirement(IItemMoveContext fromContext, IItemMoveContext toContext)
		{
			return false;
		}

		public IItemMoveContext GetAmmoMoveContext(IItemMoveContext weaponMoveContext)
		{
			return null;
		}
	}
}
