using System.Numerics;
using Models.Models.CargoInventory;
using Models.Models.FurnitureLootEntityInventory;
using Models.Models.InventoryModel;
using Models.References.CargoInventory;
using Models.References.Interact;
using Models.References.Inventory;

namespace Models.References.FurnitureLoot
{
	public static class FurnitureLootDescription
	{
		public const int MaxCount = 25;

		public const long Lifetime = 120000L;

		public const int MaxInventoryPagesCount = 16;

		public const int MaxCargoInventoryPagesCount = 2;

		public static InventoryCellsSizeDescription PageInventoryDescription
		{
			get
			{
				return null;
			}
		}

		public static CargoInventoryDescription PageCargoInventoryDescription
		{
			get
			{
				return null;
			}
		}

		public static InteractDescription InteractDescription
		{
			get
			{
				return null;
			}
		}

		public static Vector3 InteractPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public static int GetFurnitureLootInventoryPageEntityId(FurnitureLootEntityInventoryModel furnitureLootEntityInventoryModel, IInventoryModel inventoryModel)
		{
			return 0;
		}

		public static int GetFurnitureLootCargoInventorySlotEntityId(FurnitureLootEntityInventoryModel furnitureLootEntityInventoryModel, CargoInventoryModel cargoInventoryModel, CargoInventorySlotDescription slotDescription)
		{
			return 0;
		}
	}
}
