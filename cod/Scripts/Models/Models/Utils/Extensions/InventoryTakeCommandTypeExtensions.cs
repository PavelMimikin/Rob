using Models.Inventory.ItemActionModel;
using Models.Inventory.ItemActionModels;
using Models.Models.BattleCharacter;
using Models.References;

namespace Models.Utils.Extensions
{
	public static class InventoryTakeCommandTypeExtensions
	{
		public static bool TryBuildItemActionModel(IItemActionModels itemActionModels, BattleCharacterModel model, InventoryTakeCommandTypeDescription type, int slotIndex, out IItemActionModel itemActionModel)
		{
			itemActionModel = null;
			return false;
		}
	}
}
