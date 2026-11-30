using Framework.Core.Collections;
using Models.Models.AccessEntity;
using Models.Models.BattleCharacter;
using Models.Models.InteractEntity;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.LootObjectModel;
using Models.Models.LootObjectModel.Random;
using Models.Models.LootObjectModel.Static;
using Models.References.Location;

namespace Models.Models.CheckTakeLootObject
{
	public class CheckTakeLootObjectModel
	{
		private readonly ComputedLocationDescription _location;

		private readonly ReadOnly.Dictionary<int, AccessEntityModel> _accessEntities;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		public CheckTakeLootObjectModel(ComputedLocationDescription location, ReadOnly.Dictionary<int, AccessEntityModel> accessEntities, ReadOnly.Dictionary<int, IInteractEntityModel> interactEntities)
		{
		}

		public bool CheckTakeStatic(StaticLootObjectModel staticLootObjectModel, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out IInventorySlotModel costItemSlot)
		{
			costItemSlot = null;
			return false;
		}

		private bool CheckAccessGranted(StaticLootObjectModel staticLootObjectModel)
		{
			return false;
		}

		public bool CheckTakeRandom(RandomLootObjectModel randomLootObjectModel, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out IInventorySlotModel costItemSlot)
		{
			costItemSlot = null;
			return false;
		}

		private bool CheckTake(ILootObjectModel lootObjectModel, int entityId, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out IInventorySlotModel costItemSlot)
		{
			costItemSlot = null;
			return false;
		}

		private bool CheckCanPayCost(IInventoryModel inventoryModel, ILootObjectModel lootObjectModel, out IInventorySlotModel costItemSlot)
		{
			costItemSlot = null;
			return false;
		}
	}
}
