using Models.Models.BuildingLootEntityInventory;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.PositionModel;
using Models.References.BuilderLoot;
using Models.References.CargoInventory;

namespace Models.Utils.Extensions.Builder
{
	public static class BuilderLootExtensions
	{
		public static void ClearInventories(BuilderLootEntityInventoryModel model)
		{
		}

		public static int GetBuilderLootInventoryPageEntityId(BuilderLootEntityInventoryModel builderLootEntityInventoryModel, IInventoryModel inventoryModel)
		{
			return 0;
		}

		public static int GetBuilderLootCargoInventorySlotEntityId(BuilderLootEntityInventoryModel builderLootEntityInventoryModel, CargoInventoryModel cargoInventoryModel, CargoInventorySlotDescription slotDescription)
		{
			return 0;
		}

		public static IPositionModel CreateInteractPositionModel(this BuilderLootDescription description, IPositionModel basePositionModel)
		{
			return null;
		}
	}
}
