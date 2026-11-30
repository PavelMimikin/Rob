using Framework.Core.Now;
using Game.Battle.Inventory;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class UsePlate
	{
		private readonly INow _now;

		private readonly BattleCharacterModel _player;

		private readonly EquipItemMoveContext _vestMoveContext;

		public UsePlate(BattleCharacterModel player, INow now)
		{
		}

		public bool CheckContext(IItemMoveContext from, IItemMoveContext to)
		{
			return false;
		}

		public bool CheckRequirement(IItemMoveContext from, IItemMoveContext to)
		{
			return false;
		}

		public bool CheckUseItemContext(IItemMoveContext from)
		{
			return false;
		}

		public bool CheckRequirementForEquip(IItemMoveContext from)
		{
			return false;
		}
	}
}
