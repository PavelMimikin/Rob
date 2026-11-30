using Models.Models.BattleCharacter;
using Models.Models.InventorySlotModel;
using Models.References;

namespace Models.Utils.Extensions
{
	public static class ConsumableItemExtension
	{
		public static bool ContainsConsumableItem(this IInventorySlotModel inventorySlotModel)
		{
			return false;
		}

		public static bool CanUseConsumableItem(this BattleCharacterModel battleCharacter, BattleModeDescription battleMode)
		{
			return false;
		}

		public static bool CanUseConsumableItemByState(this BattleCharacterModel battleCharacter)
		{
			return false;
		}
	}
}
