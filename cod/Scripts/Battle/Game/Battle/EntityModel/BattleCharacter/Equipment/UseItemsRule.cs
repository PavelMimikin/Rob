using Framework.Core.Now;
using Game.Battle.Inventory;
using Models.Models.BattleCharacter;
using Models.Models.EquipSlotsDelays;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class UseItemsRule
	{
		private readonly UseItemModel _useItemModel;

		private readonly UseReloadWeapon _reload;

		private readonly UsePlate _usePlate;

		private readonly SingleUseItem _singleUseItem;

		private readonly BattleCharacterModel _player;

		private readonly EquipSlotsDelaysModel _equipSlotsDelaysModel;

		private readonly INow _now;

		private readonly EquipItemMoveContext _vestMoveContext;

		public UseItemsRule(UseItemModel useItemModel, UseReloadWeapon useReloadWeapon, UsePlate usePlateRule, SingleUseItem singleUseItemRule, BattleCharacterModel player, EquipSlotsDelaysModel equipSlotsDelaysModel, INow now)
		{
		}

		public void Use(IItemMoveContext from)
		{
		}

		public bool Apply(IItemMoveContext from, IItemMoveContext to)
		{
			return false;
		}

		private bool IsEquipSlotDelayActive(IItemMoveContext to)
		{
			return false;
		}

		public bool CheckRequirement(IItemMoveContext from, IItemMoveContext to)
		{
			return false;
		}

		public bool CheckContext(IItemMoveContext from, IItemMoveContext to)
		{
			return false;
		}
	}
}
